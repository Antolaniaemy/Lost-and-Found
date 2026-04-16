using System.Collections.ObjectModel;
using System.Windows.Input;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
    public partial class EditarDispositivosViewModel : BaseViewModel, IDisposable
    {
        private readonly ApiService _apiService;
        private readonly IDialogService _dialogService;
        private readonly IBleService _bleService;
        private readonly IAlarmeRssiService _alarmeService;
        private readonly IChamadaService _chamadaService;
        private readonly System.Timers.Timer _tempoTimer;
        private readonly System.Timers.Timer _rssiScanTimer;
        private readonly System.Timers.Timer _alarmeTimer;
        private bool _alarmeAtivo;
        private bool _monitoramentoAtivo = true;
        private bool _alarmeParadoPermanente = false;
        private bool _envioComandosAtivo = true;

        private DateTime _ultimaMudancaAlarme = DateTime.MinValue;
        private bool _estadoAlarmeDesejado = false;
        private const int DEBOUNCE_MS = 5000;

        public ObservableCollection<DispositivoPareadoModel> Dispositivos { get; } = new();
        public ICommand RemoverCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand PararAlarmeCommand { get; }
        public ICommand TestarAlarmeCommand { get; }
        public ICommand PausarMonitoramentoCommand { get; }
        public ICommand RetomarMonitoramentoCommand { get; }

        private bool _monitoramentoPausado;
        public bool MonitoramentoPausado
        {
            get => _monitoramentoPausado;
            set => SetProperty(ref _monitoramentoPausado, value);
        }

        public EditarDispositivosViewModel(
            ApiService apiService,
            IDialogService dialogService,
            IBleService bleService,
            IAlarmeRssiService alarmeService,
            IChamadaService chamadaService)
        {
            _apiService = apiService;
            _dialogService = dialogService;
            _bleService = bleService;
            _alarmeService = alarmeService;
            _chamadaService = chamadaService;

            TestarAlarmeCommand = new Command(() => _alarmeService.IniciarAlarme());
            RemoverCommand = new Command<DispositivoPareadoModel>(async d => await RemoverAsync(d));
            RefreshCommand = new Command(async () => await CarregarAsync());
            PararAlarmeCommand = new Command(async () => await PararAlarmePermanenteAsync());
            PausarMonitoramentoCommand = new Command(async () => await PausarMonitoramentoAsync());
            RetomarMonitoramentoCommand = new Command(async () => await RetomarMonitoramentoAsync());

            _bleService.DeviceStatusChanged += OnDeviceStatusChanged;

            _tempoTimer = new System.Timers.Timer(1000);
            _tempoTimer.Elapsed += (s, e) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    foreach (var d in Dispositivos)
                        d.OnPropertyChanged(nameof(DispositivoPareadoModel.TempoConexao));
                });
            };
            _tempoTimer.Start();

            _rssiScanTimer = new System.Timers.Timer(10000);
            _rssiScanTimer.Elapsed += async (s, e) => await AtualizarRssiAsync();
            _rssiScanTimer.Start();

            _alarmeTimer = new System.Timers.Timer(1 * 60 * 1000);
            _alarmeTimer.Elapsed += OnAlarmeTimerElapsed;
            _alarmeTimer.AutoReset = false;

            Task.Run(CarregarAsync);
        }

        private async Task PausarMonitoramentoAsync()
        {
            var confirm = await _dialogService.ShowConfirmationAsync(
                "Pausar Monitoramento",
                "⚠️ ATENÇÃO: Ao pausar o monitoramento:\n\n" +
                "• O alarme será desativado\n" +
                "• Nenhum alerta será enviado para os dispositivos\n" +
                "• Os dispositivos deixarão de emitir som quando se afastar\n\n" +
                "Deseja continuar?",
                "Sim, Pausar",
                "Cancelar");

            if (!confirm) return;

            _monitoramentoAtivo = false;
            _envioComandosAtivo = false;
            MonitoramentoPausado = true;

            // FORÇAR PARAGEM DO ALARME IMEDIATAMENTE
            if (_alarmeAtivo)
            {
                _alarmeAtivo = false;
                _alarmeService.PararAlarme();
                _alarmeTimer.Stop();
                System.Diagnostics.Debug.WriteLine("🔇 Alarme forçado a parar durante pausa do monitoramento");
            }

            // Reset das variáveis de estado do alarme
            _estadoAlarmeDesejado = false;
            _ultimaMudancaAlarme = DateTime.MinValue;

            Preferences.Set("MonitoramentoAtivo", false);

            await EnviarComandoStopParaTodosDispositivos();

            await _dialogService.ShowAlertAsync("Monitoramento Pausado",
                "✅ O monitoramento foi pausado.\n\n" +
                "• Os dispositivos não emitirão alarmes\n" +
                "• O alarme do telefone também está desativado\n" +
                "• Clique em 'Retomar Monitoramento' para reativar.", "OK");
        }

        private async Task EnviarComandoStopParaTodosDispositivos()
        {
            try
            {
                foreach (var dispositivo in Dispositivos.Where(d => d.Conectado))
                {
                    System.Diagnostics.Debug.WriteLine($"🔇 Enviando comando STOP para {dispositivo.Nome}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao enviar STOP: {ex.Message}");
            }
        }

        private async Task RetomarMonitoramentoAsync()
        {
            _monitoramentoAtivo = true;
            _envioComandosAtivo = true;
            MonitoramentoPausado = false;
            _alarmeParadoPermanente = false;

            Preferences.Set("MonitoramentoAtivo", true);

            await _dialogService.ShowAlertAsync("Monitoramento Ativado",
                "✅ O monitoramento foi reativado.\n\n" +
                "• Os dispositivos voltarão a emitir alarmes quando se afastar\n" +
                "• O sistema de segurança está novamente ativo.", "OK");
        }

        private async Task PararAlarmePermanenteAsync()
        {
            string enteredPassword = await Application.Current.MainPage.DisplayPromptAsync(
                "Confirmar",
                "Digite a sua senha para parar o alarme permanentemente:",
                "OK", "Cancelar",
                placeholder: "Senha",
                maxLength: 20,
                keyboard: Keyboard.Text);

            if (string.IsNullOrEmpty(enteredPassword))
                return;

            string storedPassword = await SecureStorage.GetAsync("UserPassword");
            if (storedPassword == enteredPassword)
            {
                _alarmeAtivo = false;
                _alarmeParadoPermanente = true;
                _alarmeService.PararAlarme();
                _alarmeTimer.Stop();

                await EnviarComandoStopParaTodosDispositivos();

                await _dialogService.ShowAlertAsync("Sucesso", "Alarme parado permanentemente.", "OK");
                System.Diagnostics.Debug.WriteLine("🔇 Alarme parado permanentemente pelo utilizador");
            }
            else
            {
                await _dialogService.ShowAlertAsync("Erro", "Senha incorreta.", "OK");
            }
        }

        private void OnAlarmeTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            _alarmeTimer.Stop();

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                _alarmeService.PararAlarme();
                _alarmeAtivo = false;

                var permissionService = MauiProgram.Services?.GetService<PermissionService>();
                if (permissionService != null)
                {
                    if (!permissionService.HasCallPhonePermission())
                    {
                        var granted = await permissionService.RequestCallPhonePermissionAsync();
                        if (!granted)
                        {
                            await _dialogService.ShowAlertAsync("Permissão", "Permissão para chamadas não concedida.", "OK");
                            return;
                        }
                    }
                }

                try
                {
                    _chamadaService.FazerChamada("931502712");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao fazer chamada: {ex.Message}");
                }
            });
        }

        private async Task AtualizarRssiAsync()
        {
            if (IsBusy) return;

            // PRIMEIRA VERIFICAÇÃO - SAI IMEDIATAMENTE SE MONITORAMENTO PAUSADO
            if (!_monitoramentoAtivo || !_envioComandosAtivo)
            {
                System.Diagnostics.Debug.WriteLine($"[ALARME] AtualizarRssiAsync ignorado - MonitoramentoAtivo:{_monitoramentoAtivo}, EnvioComandos:{_envioComandosAtivo}");
                return;
            }

            try
            {
                var macs = Dispositivos.Select(d => d.MacAddress).Where(m => !string.IsNullOrEmpty(m)).ToList();
                if (!macs.Any()) return;
                var dispositivosScan = await _bleService.ScanForRssiAsync(macs);

                foreach (var deviceScan in dispositivosScan)
                {
                    var macScan = deviceScan.Name?.Replace("LF_", "").ToUpperInvariant();
                    if (string.IsNullOrEmpty(macScan)) continue;
                    var dispositivo = Dispositivos.FirstOrDefault(d => d.MacAddress == macScan);
                    if (dispositivo != null)
                    {
                        dispositivo.Rssi = deviceScan.Rssi;
                    }
                }

                // SÓ verifica alarme se monitoramento estiver ATIVO
                if (_monitoramentoAtivo && !_alarmeParadoPermanente && _envioComandosAtivo)
                {
                    await VerificarAlarmeRssi();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro RSSI: {ex.Message}");
            }
        }

        private void OnDeviceStatusChanged(object? sender, DispositivoBleModel device)
        {
            if (device == null) return;

            string mac = device.MacAddress?.Trim().ToUpperInvariant() ?? "";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                var existente = Dispositivos.FirstOrDefault(d =>
                    d.MacAddress?.Trim().ToUpperInvariant() == mac);

                if (existente != null)
                {
                    bool estavaConectado = existente.Conectado;
                    existente.Conectado = device.Estado == "Conectado";
                    existente.Rssi = device.Rssi;
                    if (!string.IsNullOrEmpty(device.Tipo))
                    {
                        existente.Tipo = device.Tipo;
                    }

                    if (existente.Conectado && !estavaConectado)
                    {
                        existente.DataConexao = DateTime.Now;
                        existente.UltimaVezVisto = DateTime.Now;
                        System.Diagnostics.Debug.WriteLine($"[GERIR] ✅ {existente.Nome} CONECTOU");
                    }
                    else if (!existente.Conectado && estavaConectado)
                    {
                        existente.UltimaVezVisto = DateTime.Now;
                        System.Diagnostics.Debug.WriteLine($"[GERIR] ❌ {existente.Nome} DESCONECTOU");
                    }
                    else if (existente.Conectado)
                    {
                        System.Diagnostics.Debug.WriteLine($"[GERIR] 📡 {existente.Nome} RSSI: {existente.Rssi} dBm");
                    }

                    existente.OnPropertyChanged(nameof(DispositivoPareadoModel.Conectado));
                    existente.OnPropertyChanged(nameof(DispositivoPareadoModel.Rssi));
                    existente.OnPropertyChanged(nameof(DispositivoPareadoModel.Estado));
                    existente.OnPropertyChanged(nameof(DispositivoPareadoModel.CorEstado));
                    existente.OnPropertyChanged(nameof(DispositivoPareadoModel.TempoConexao));
                }

                // SÓ verifica alarme se monitoramento estiver ATIVO
                if (_monitoramentoAtivo && !_alarmeParadoPermanente && _envioComandosAtivo)
                {
                    _ = VerificarAlarmeRssi();
                }
                else
                {
                    // Se o alarme estiver ativo e o monitoramento foi pausado, para o alarme imediatamente
                    if (_alarmeAtivo)
                    {
                        _alarmeAtivo = false;
                        _alarmeService.PararAlarme();
                        _alarmeTimer.Stop();
                        System.Diagnostics.Debug.WriteLine($"[ALARME] Parado porque monitoramento foi pausado");
                    }
                }
            });
        }

        private async Task VerificarAlarmeRssi()
        {
            // VERIFICAÇÃO MAIS RÍGIDA NO INÍCIO
            if (!_monitoramentoAtivo || _alarmeParadoPermanente || !_envioComandosAtivo)
            {
                // Se o alarme estiver ativo, para-o imediatamente
                if (_alarmeAtivo)
                {
                    _alarmeAtivo = false;
                    _alarmeService.PararAlarme();
                    _alarmeTimer.Stop();
                    System.Diagnostics.Debug.WriteLine($"[ALARME] Parado - Monitoramento:{_monitoramentoAtivo}, EnvioComandos:{_envioComandosAtivo}, AlarmePermanente:{_alarmeParadoPermanente}");
                }
                return;
            }

            var conectados = Dispositivos.Where(d => d.Conectado).ToList();
            bool todosAfastados = conectados.Any() && conectados.All(d => d.Rssi < -85);

            if (todosAfastados != _estadoAlarmeDesejado)
            {
                _estadoAlarmeDesejado = todosAfastados;
                _ultimaMudancaAlarme = DateTime.Now;
                System.Diagnostics.Debug.WriteLine($"⏳ [ALARME] Mudança detectada. Novo estado desejado: {(_estadoAlarmeDesejado ? "ATIVAR" : "DESATIVAR")}. Aguardando {DEBOUNCE_MS / 1000}s...");
                return;
            }

            if (_estadoAlarmeDesejado != _alarmeAtivo)
            {
                var tempoDecorrido = (DateTime.Now - _ultimaMudancaAlarme).TotalMilliseconds;
                if (tempoDecorrido >= DEBOUNCE_MS)
                {
                    if (_estadoAlarmeDesejado && !_alarmeAtivo)
                    {
                        _alarmeAtivo = true;
                        _alarmeService.IniciarAlarme();
                        _alarmeTimer.Start();
                        System.Diagnostics.Debug.WriteLine("🚨 Alarme RSSI ativado!");
                    }
                    else if (!_estadoAlarmeDesejado && _alarmeAtivo)
                    {
                        _alarmeAtivo = false;
                        _alarmeService.PararAlarme();
                        _alarmeTimer.Stop();
                        System.Diagnostics.Debug.WriteLine("✅ Alarme RSSI desativado.");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"⏳ [ALARME] Aguardando estabilização: {tempoDecorrido:F0}ms / {DEBOUNCE_MS}ms");
                }
            }
        }

        private async Task CarregarAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var dispositivos = await _apiService.GetMyDevices();
                if (dispositivos == null) return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Dispositivos.Clear();
                    foreach (var d in dispositivos)
                    {
                        d.MacAddress = d.MacAddress?.Trim().ToUpperInvariant() ?? "";
                        d.Conectado = false;
                        d.Rssi = 0;

                        // 👇 GARANTIR QUE O TIPO É CARREGADO
                        if (string.IsNullOrEmpty(d.Tipo))
                        {
                            d.Tipo = "Desconhecido";
                        }

                        Dispositivos.Add(d);
                        System.Diagnostics.Debug.WriteLine($"[GERIR] Adicionado: {d.Nome} - MAC: {d.MacAddress} - Tipo: {d.Tipo}");
                    }
                });
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", ex.Message, "OK");
                System.Diagnostics.Debug.WriteLine($"[GERIR] Erro: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RemoverAsync(DispositivoPareadoModel dispositivo)
        {
            if (dispositivo == null) return;
            bool confirm = await _dialogService.ShowConfirmationAsync("Remover", $"Remover {dispositivo.Nome}?", "Sim", "Não");
            if (!confirm) return;

            try
            {
                bool removido = await _apiService.RemoveDevice(dispositivo.Id);
                if (removido)
                {
                    var savedMacs = Preferences.Get("PairedDevices", "");
                    var macs = savedMacs.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    macs.Remove(dispositivo.MacAddress);
                    Preferences.Set("PairedDevices", string.Join(",", macs));
                    MainThread.BeginInvokeOnMainThread(() => Dispositivos.Remove(dispositivo));
                    await _dialogService.ShowAlertAsync("Sucesso", "Dispositivo removido.", "OK");
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Erro", "Falha ao remover.", "OK");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", ex.Message, "OK");
            }
        }

        public void Dispose()
        {
            _tempoTimer?.Stop();
            _tempoTimer?.Dispose();
            _rssiScanTimer?.Stop();
            _rssiScanTimer?.Dispose();
            _alarmeTimer?.Stop();
            _alarmeTimer?.Dispose();
            _bleService.DeviceStatusChanged -= OnDeviceStatusChanged;

            GC.SuppressFinalize(this);
        }
    }
}
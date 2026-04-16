using System.Collections.ObjectModel;
using System.Windows.Input;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;
using Lostandfound.Messages;
using Plugin.BLE.Abstractions.Contracts;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using CommunityToolkit.Mvvm.Messaging;

namespace Lostandfound.ViewModels
{
    public partial class DispositivosListViewModel : BaseViewModel
    {
        private readonly IBleService _bleService;
        private readonly ApiService _apiService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<DispositivoBleModel> DispositivosEncontrados { get; } = new();

        private bool _canScan = true;
        public bool CanScan
        {
            get => _canScan;
            set => SetProperty(ref _canScan, value);
        }

        public ICommand ScanCommand { get; }
        public ICommand ConnectCommand { get; }

        public DispositivosListViewModel(
            IBleService bleService,
            ApiService apiService,
            IDialogService dialogService)
        {
            Title = "Procurar Dispositivos";
            _bleService = bleService;
            _apiService = apiService;
            _dialogService = dialogService;

            ScanCommand = new Command(async () => await ScanAsync());
            ConnectCommand = new Command<DispositivoBleModel>(async device => await ConnectAsync(device));

            _bleService.DeviceStatusChanged += OnDeviceStatusChanged;
        }

        private static void Log(string mensagem)
        {
            System.Diagnostics.Debug.WriteLine($"[DispositivosList] {mensagem}");
        }

        private async Task ScanAsync()
        {
            if (IsBusy) return;

            var podeAdicionar = await VerificarLimiteDispositivosAsync();
            if (!podeAdicionar)
            {
                await _dialogService.ShowAlertAsync(
                    "Limite Atingido",
                    "Já atingiu o máximo de 3 dispositivos. Remova um para adicionar outro.",
                    "OK");
                return;
            }

            var granted = await BlePermissions.RequestAsync();
            if (!granted)
            {
                await _dialogService.ShowAlertAsync(
                    "Permissão",
                    "Ative a localização para procurar dispositivos BLE",
                    "OK");
                return;
            }

            IsBusy = true;
            CanScan = false;

            try
            {
                DispositivosEncontrados.Clear();
                var devices = await _bleService.ScanAsync();
                Log($"Scan concluído. Encontrados {devices.Count} dispositivos.");

                foreach (var device in devices)
                {
                    var disponivel = await VerificarDisponibilidadeDispositivo(device.Name ?? "");
                    if (disponivel)
                    {
                        DispositivosEncontrados.Add(new DispositivoBleModel
                        {
                            DeviceGuid = device.Id,
                            Nome = device.Name ?? "Sem nome",
                            Estado = "Disponível",
                            Device = device,
                            MacAddress = device.Name?.Replace("LF_", "") ?? "",
                            Tipo = "Desconhecido"
                        });
                        Log($"Dispositivo adicionado: {device.Name}");
                    }
                }
            }
            finally
            {
                IsBusy = false;
                CanScan = true;
            }
        }

        private static async Task<bool> VerificarLimiteDispositivosAsync()
        {
            try
            {
                var client = new HttpClient();
                var token = Preferences.Get("AuthToken", "");
                if (string.IsNullOrEmpty(token))
                    return true;

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync("http://192.168.1.152:5153/api/Ble/my");

                if (response.IsSuccessStatusCode)
                {
                    var devices = await response.Content.ReadFromJsonAsync<List<DispositivoPareadoModel>>();
                    return devices?.Count < 2;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao verificar limite: {ex.Message}");
            }

            return true;
        }

        private static async Task<bool> VerificarDisponibilidadeDispositivo(string deviceName)
        {
            try
            {
                var mac = deviceName.Replace("LF_", "");
                var client = new HttpClient();
                var token = Preferences.Get("AuthToken", "");
                if (string.IsNullOrEmpty(token))
                    return true;

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.PostAsJsonAsync("http://192.168.1.152:5153/api/Ble/verificar-disponibilidade",
                    new { MacAddress = mac });

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return true;
            }
        }

        private async Task<string> PerguntarTipoDispositivo()
        {
            var opcoes = new[] { "Chave", "Carteira", "Telemóvel", "Tablet", "Portátil", "Mochila", "Outro" };

            var result = await Application.Current.MainPage.DisplayActionSheet(
                "Que tipo de dispositivo é este?",
                "Cancelar",
                null,
                opcoes);

            return result ?? "Desconhecido";
        }

        private async Task ConnectAsync(DispositivoBleModel model)
        {
            if (model == null || IsBusy) return;

            try
            {
                model.Estado = "Conectando...";
                Log($"Tentando conectar a {model.Nome}...");

                await _bleService.ConnectAsync(model.Device!);

                var macAddress = model.Nome.Replace("LF_", "");

                // 👇 PERGUNTAR O TIPO DO DISPOSITIVO
                string tipo = await PerguntarTipoDispositivo();
                model.Tipo = tipo;

                await SalvarDispositivoPareado(model, tipo);

                model.MacAddress = macAddress;
                model.Estado = "Conectado";

                WeakReferenceMessenger.Default.Send(new DeviceStatusChangedMessage(model));

                await _dialogService.ShowAlertAsync("Sucesso", $"Dispositivo {model.Nome} ({tipo}) conectado!", "OK");
                Log($"Dispositivo {model.Nome} conectado com sucesso");
            }
            catch (Exception ex)
            {
                Log($"Erro ao conectar: {ex.Message}");
                await _dialogService.ShowAlertAsync("Erro", $"Falha ao conectar: {ex.Message}", "OK");
                model.Estado = "Erro";
            }
        }

        private void OnDeviceStatusChanged(object? sender, DispositivoBleModel device)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var existing = DispositivosEncontrados.FirstOrDefault(d => d.DeviceGuid == device.DeviceGuid);
                if (existing != null)
                {
                    existing.Estado = device.Estado;
                    existing.Rssi = device.Rssi;
                    existing.Tipo = device.Tipo;

                    if (string.IsNullOrEmpty(existing.MacAddress) && !string.IsNullOrEmpty(existing.Nome))
                    {
                        existing.MacAddress = existing.Nome.Replace("LF_", "");
                    }
                }

                if (string.IsNullOrEmpty(device.MacAddress) && !string.IsNullOrEmpty(device.Nome))
                {
                    device.MacAddress = device.Nome.Replace("LF_", "");
                }

                System.Diagnostics.Debug.WriteLine($"=================================");
                System.Diagnostics.Debug.WriteLine($"📱 Enviando mensagem de status:");
                System.Diagnostics.Debug.WriteLine($"   Nome: {device.Nome}");
                System.Diagnostics.Debug.WriteLine($"   Tipo: {device.Tipo}");
                System.Diagnostics.Debug.WriteLine($"   MAC: {device.MacAddress}");
                System.Diagnostics.Debug.WriteLine($"   Estado: {device.Estado}");
                System.Diagnostics.Debug.WriteLine($"   RSSI: {device.Rssi}");
                System.Diagnostics.Debug.WriteLine($"=================================");

                WeakReferenceMessenger.Default.Send(new DeviceStatusChangedMessage(device));
            });
        }

        private async Task SalvarDispositivoPareado(DispositivoBleModel model, string tipo)
        {
            try
            {
                Log($"Tentando salvar dispositivo {model.Nome} com MAC {model.MacAddress}, Tipo: {tipo}");

                bool sucesso = await _apiService.BindDevice(model.Nome, model.MacAddress, "Tracker", tipo);

                if (sucesso)
                {
                    var savedMacs = Preferences.Get("PairedDevices", "");
                    var macs = savedMacs.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (!macs.Contains(model.MacAddress))
                    {
                        macs.Add(model.MacAddress);
                        Preferences.Set("PairedDevices", string.Join(",", macs));
                        Log($"✅ MAC {model.MacAddress} guardado para reconexão");
                    }
                }
                else
                {
                    Log($"❌ Falha ao salvar dispositivo na API");
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Erro ao salvar dispositivo: {ex.Message}");
            }
        }
    }
}
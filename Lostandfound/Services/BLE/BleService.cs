using Lostandfound.Models;
using Microsoft.Maui.Devices;
using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;
using Plugin.BLE.Abstractions;
using System.Collections.ObjectModel;
using System.Text;

namespace Lostandfound.Services
{
    public class BleService : IBleService
    {
        private readonly IBluetoothLE _ble;
        private readonly IAdapter _adapter;

        private readonly Guid SERVICE_UUID = Guid.Parse("12345678-1234-1234-1234-1234567890ab");
        private readonly Guid CHARACTERISTIC_UUID = Guid.Parse("abcd1234-5678-1234-5678-abcdef123456");

        private Dictionary<Guid, IDevice> connectedDevices = new();
        private Dictionary<Guid, ICharacteristic> characteristics = new();
        private Dictionary<string, int> _dispositivoIdCache = new();
        private Dictionary<string, string> _dispositivoTipoCache = new();

        public ObservableCollection<IDevice> Devices { get; } = new();

        public event EventHandler<DispositivoBleModel>? DeviceStatusChanged;
        public event EventHandler<string>? LogEvent;
        public event EventHandler<IDevice>? DeviceDiscovered;

        public BleService()
        {
            _ble = CrossBluetoothLE.Current;
            _adapter = _ble.Adapter;

            _adapter.DeviceDisconnected += OnDeviceDisconnected;
            _adapter.DeviceConnected += OnDeviceConnected;
            _ble.StateChanged += async (s, e) =>
            {
                Log($"📱 Estado do Bluetooth mudou: {e.NewState}");
                if (e.NewState == BluetoothState.On)
                {
                    Log("📱 Bluetooth ligado - tentando reconexão imediata...");
                    await Task.Delay(1000);
                    await TryAutoReconnectAsync();

                    // Iniciar serviço de reconexão se não estiver ativo
                    var reconexaoService = MauiProgram.Services?.GetService<ReconexaoService>();
                    reconexaoService?.Start();
                }
            };
        }

        private void Log(string text) => LogEvent?.Invoke(this, $"{DateTime.Now:HH:mm:ss} - {text}");

        private async Task<int?> ObterDispositivoIdPorMac(string mac)
        {
            try
            {
                if (string.IsNullOrEmpty(mac))
                {
                    Log("⚠️ MAC vazio ao tentar obter ID do dispositivo");
                    return null;
                }
                if (_dispositivoIdCache.TryGetValue(mac, out var cachedId)) return cachedId;

                var apiService = MauiProgram.Services?.GetService<ApiService>();
                if (apiService == null)
                {
                    Log("⚠️ ApiService não disponível");
                    return null;
                }

                var dispositivos = await apiService.GetMyDevices();
                var dispositivo = dispositivos?.FirstOrDefault(d => d.MacAddress == mac);
                if (dispositivo != null)
                {
                    _dispositivoIdCache[mac] = dispositivo.Id;
                    _dispositivoTipoCache[mac] = dispositivo.Tipo ?? "Desconhecido";
                    return dispositivo.Id;
                }
                return null;
            }
            catch (Exception ex)
            {
                Log($"Erro ao obter ID do dispositivo: {ex.Message}");
                return null;
            }
        }

        private async Task<string> ObterTipoDispositivo(string mac)
        {
            try
            {
                if (string.IsNullOrEmpty(mac)) return "Dispositivo";

                if (_dispositivoTipoCache.TryGetValue(mac, out var cachedTipo))
                    return cachedTipo;

                var apiService = MauiProgram.Services?.GetService<ApiService>();
                if (apiService == null) return "Dispositivo";

                var dispositivos = await apiService.GetMyDevices();
                var dispositivo = dispositivos?.FirstOrDefault(d => d.MacAddress == mac);
                if (dispositivo != null && !string.IsNullOrEmpty(dispositivo.Tipo))
                {
                    _dispositivoTipoCache[mac] = dispositivo.Tipo;
                    return dispositivo.Tipo;
                }
            }
            catch (Exception ex)
            {
                Log($"Erro ao obter tipo: {ex.Message}");
            }

            return "Dispositivo";
        }

        private async Task EnviarNotificacao(string tipoDispositivo, string estado, int rssi)
        {
            try
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    string titulo = "";
                    string mensagem = "";
                    string icone = "";

                    // Ícone baseado no tipo
                    string iconeTipo = tipoDispositivo switch
                    {
                        "Chave" => "🔑",
                        "Carteira" => "👛",
                        "Telemóvel" => "📱",
                        "Tablet" => "📟",
                        "Portátil" => "💻",
                        "Mochila" => "🎒",
                        _ => "⚠️"
                    };

                    switch (estado)
                    {
                        case "afastado":
                            titulo = $"{iconeTipo} {tipoDispositivo} a afastar-se!";
                            mensagem = $"O {tipoDispositivo} está a ficar fora de alcance. (Sinal: {rssi} dBm)";
                            break;
                        case "critico":
                            titulo = $"🚨 {iconeTipo} {tipoDispositivo} muito distante!";
                            mensagem = $"O {tipoDispositivo} está muito longe! Verifique imediatamente. (Sinal: {rssi} dBm)";
                            break;
                        case "recuperado":
                            titulo = $"✅ {iconeTipo} {tipoDispositivo} recuperado!";
                            mensagem = $"O {tipoDispositivo} voltou a estar perto.";
                            break;
                        default:
                            return;
                    }

                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert(titulo, mensagem, "OK");
                    }
                });
            }
            catch (Exception ex)
            {
                Log($"Erro ao enviar notificação: {ex.Message}");
            }
        }

        private async Task RegistrarEvento(string tipo, int? dispositivoId = null, int? rssi = null, string? descricao = null)
        {
            try
            {
                // Só registar evento se tivermos um dispositivoId válido
                if (!dispositivoId.HasValue || dispositivoId.Value <= 0)
                {
                    Log($"⚠️ Evento '{tipo}' ignorado - DispositivoId inválido: {dispositivoId}");
                    return;
                }

                var apiService = MauiProgram.Services?.GetService<ApiService>();
                if (apiService != null)
                {
                    var sucesso = await apiService.RegistrarEvento(tipo, dispositivoId, rssi, descricao);
                    if (sucesso)
                    {
                        Log($"✅ Evento '{tipo}' registado para dispositivo {dispositivoId}");
                    }
                    else
                    {
                        Log($"❌ Falha ao registar evento '{tipo}' para dispositivo {dispositivoId}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Erro ao registar evento: {ex.Message}");
            }
        }

        private async void OnDeviceConnected(object? sender, DeviceEventArgs e)
        {
            var mac = e.Device.Name?.Replace("LF_", "");

            // Tentar obter o ID do dispositivo
            var dispositivoId = await ObterDispositivoIdPorMac(mac ?? "");

            if (dispositivoId.HasValue && dispositivoId.Value > 0)
            {
                await RegistrarEvento("CONECTADO", dispositivoId, e.Device.Rssi);
                Log($"✅ Evento CONECTADO registado para {e.Device.Name} (ID: {dispositivoId})");
            }
            else
            {
                Log($"⚠️ Não foi possível registar evento CONECTADO para {e.Device.Name} - Dispositivo não encontrado na base de dados");
            }

            DeviceStatusChanged?.Invoke(this, new DispositivoBleModel
            {
                DeviceGuid = e.Device.Id,
                Nome = e.Device.Name ?? "Desconhecido",
                Estado = "Conectado",
                Rssi = e.Device.Rssi,
                MacAddress = mac ?? ""
            });
            Log($"Dispositivo conectado: {e.Device.Name}");
        }

        public async Task<List<IDevice>> ScanAsync()
        {
            Devices.Clear();
            if (!_ble.IsOn)
            {
                Log("Bluetooth desligado");
                return new List<IDevice>();
            }
            Log("Scan iniciado");
            _adapter.DeviceDiscovered -= OnDeviceDiscovered;
            _adapter.DeviceDiscovered += OnDeviceDiscovered;
            await _adapter.StartScanningForDevicesAsync();
            await Task.Delay(5000);
            await _adapter.StopScanningForDevicesAsync();
            Log("Scan terminado");
            return Devices.ToList();
        }

        public async Task<bool> TryAutoReconnectAsync()
        {
            try
            {
                var savedMacs = Preferences.Get("PairedDevices", "");
                if (string.IsNullOrEmpty(savedMacs))
                {
                    return false;
                }

                var macs = savedMacs.Split(',', StringSplitOptions.RemoveEmptyEntries);

                if (!_ble.IsOn)
                {
                    Log("Bluetooth desligado - reconexão adiada");
                    return false;
                }

                int reconectados = 0;

                // Verificar dispositivos já conectados
                foreach (var mac in macs)
                {
                    var dispositivoConectado = connectedDevices.Values.FirstOrDefault(d =>
                        d.Name != null && d.Name.Contains(mac) && d.State == DeviceState.Connected);

                    if (dispositivoConectado != null)
                    {
                        Log($"✅ {dispositivoConectado.Name} já está conectado");
                        reconectados++;
                    }
                }

                if (reconectados == macs.Length)
                {
                    return true;
                }

                // Scan mais curto para reconexão
                Log("🔍 Scan rápido para reconexão...");

                var dispositivosEncontrados = new List<IDevice>();

                void DeviceDiscoveredHandler(object? s, DeviceEventArgs e)
                {
                    if (!string.IsNullOrEmpty(e.Device.Name) && e.Device.Name.StartsWith("LF_"))
                    {
                        dispositivosEncontrados.Add(e.Device);
                        Log($"📡 Encontrado: {e.Device.Name}");
                    }
                }

                _adapter.DeviceDiscovered += DeviceDiscoveredHandler;
                await _adapter.StartScanningForDevicesAsync();
                await Task.Delay(3000); // Scan de apenas 3 segundos
                await _adapter.StopScanningForDevicesAsync();
                _adapter.DeviceDiscovered -= DeviceDiscoveredHandler;

                // Tentar conectar
                foreach (var mac in macs)
                {
                    if (connectedDevices.Values.Any(d => d.Name != null && d.Name.Contains(mac) && d.State == DeviceState.Connected))
                    {
                        reconectados++;
                        continue;
                    }

                    var device = dispositivosEncontrados.FirstOrDefault(d =>
                        d.Name != null && d.Name.Contains(mac));

                    if (device != null)
                    {
                        Log($"🔄 Conectando a {device.Name}...");

                        try
                        {
                            await ConnectAsync(device);
                            reconectados++;
                            Log($"✅ Reconectado com sucesso a {device.Name}");
                            await Task.Delay(1000);
                        }
                        catch (Exception ex)
                        {
                            Log($"❌ Falha ao conectar: {ex.Message}");
                        }
                    }
                }

                Log($"📊 Reconexão: {reconectados}/{macs.Length} dispositivos conectados");
                return reconectados > 0;
            }
            catch (Exception ex)
            {
                Log($"❌ Erro na reconexão: {ex.Message}");
                return false;
            }
        }

        public async Task<List<IDevice>> ScanForRssiAsync(List<string>? macs = null, int durationMs = 3000)
        {
            if (!_ble.IsOn) { Log("Bluetooth desligado"); return new List<IDevice>(); }
            var encontrados = new List<IDevice>();
            void Handler(object? s, DeviceEventArgs e)
            {
                if (string.IsNullOrEmpty(e.Device.Name) || !e.Device.Name.StartsWith("LF_")) return;
                var mac = e.Device.Name.Replace("LF_", "").ToUpperInvariant();
                if (macs == null || macs.Contains(mac))
                {
                    encontrados.Add(e.Device);
                    Log($"ScanRSSI: {e.Device.Name} (MAC={mac}) RSSI={e.Device.Rssi}");
                }
            }
            _adapter.DeviceDiscovered += Handler;
            await _adapter.StartScanningForDevicesAsync();
            await Task.Delay(durationMs);
            await _adapter.StopScanningForDevicesAsync();
            _adapter.DeviceDiscovered -= Handler;
            Log($"Scan RSSI: {encontrados.Count} dispositivos encontrados");
            return encontrados;
        }

        private void OnDeviceDiscovered(object sender, DeviceEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Device.Name) || !e.Device.Name.StartsWith("LF_"))
                return;

            if (Devices.All(d => d.Id != e.Device.Id))
                Devices.Add(e.Device);

            DeviceDiscovered?.Invoke(this, e.Device);

            var macAddress = e.Device.Name.Replace("LF_", "");
            Log($"Encontrado: {e.Device.Name} - MAC: {macAddress} - RSSI: {e.Device.Rssi}");
        }

        public async Task ConnectAsync(IDevice device)
        {
            if (connectedDevices.Count >= 2)
            {
                Log("Limite de 2 dispositivos atingido");
                return;
            }
            try
            {
                Log("Conectando a " + device.Name);
                await _adapter.ConnectToDeviceAsync(device);
                await Task.Delay(1000);
                var service = await device.GetServiceAsync(SERVICE_UUID);
                if (service == null) { Log("Serviço BLE não encontrado"); return; }
                var characteristic = await service.GetCharacteristicAsync(CHARACTERISTIC_UUID);
                if (characteristic == null) { Log("Characteristic não encontrada"); return; }
                await characteristic.StartUpdatesAsync();
                connectedDevices[device.Id] = device;
                characteristics[device.Id] = characteristic;

                var mac = device.Name?.Replace("LF_", "");
                var dispositivoId = await ObterDispositivoIdPorMac(mac ?? "");
                await RegistrarEvento("CONECTADO", dispositivoId, device.Rssi);
                DeviceStatusChanged?.Invoke(this, new DispositivoBleModel
                {
                    DeviceGuid = device.Id,
                    Nome = device.Name,
                    Estado = "Conectado",
                    Rssi = device.Rssi,
                    MacAddress = mac ?? "",
                    Tipo = await ObterTipoDispositivo(mac ?? "")
                });
                StartRssiMonitoring(device);
            }
            catch (Exception ex)
            {
                Log("Erro conexão: " + ex.Message);
                DeviceStatusChanged?.Invoke(this, new DispositivoBleModel
                {
                    DeviceGuid = device.Id,
                    Nome = device.Name,
                    Estado = "Erro",
                    Rssi = 0
                });
            }
        }

        private async void StartRssiMonitoring(IDevice device)
        {
            int reconexoes = 0;
            DateTime ultimaLeitura = DateTime.Now;
            bool notificacaoEnviada = false;
            string ultimoEstado = "";
            string tipoDispositivo = "Dispositivo";
            int errosConsecutivos = 0;

            while (true)
            {
                try
                {
                    // Verificar se o dispositivo está conectado
                    if (device.State != DeviceState.Connected)
                    {
                        errosConsecutivos++;
                        Log($"🔄 Dispositivo {device.Name} desconectado (tentativa {reconexoes + 1}/10)");

                        if (reconexoes < 10)
                        {
                            try
                            {
                                // Tentar reconectar
                                await _adapter.ConnectToDeviceAsync(device);
                                await Task.Delay(2000);

                                if (device.State == DeviceState.Connected)
                                {
                                    Log($"✅ Reconectado com sucesso a {device.Name} após {reconexoes + 1} tentativas");
                                    reconexoes = 0;
                                    errosConsecutivos = 0;

                                    // Restaurar characteristic
                                    var servico = await device.GetServiceAsync(SERVICE_UUID);
                                    if (servico != null)
                                    {
                                        var charact = await servico.GetCharacteristicAsync(CHARACTERISTIC_UUID);
                                        if (charact != null)
                                        {
                                            characteristics[device.Id] = charact;
                                            await charact.StartUpdatesAsync();
                                        }
                                    }
                                    continue;
                                }
                            }
                            catch (Exception ex)
                            {
                                Log($"Erro na tentativa de reconexão: {ex.Message}");
                            }

                            reconexoes++;
                            await Task.Delay(5000);
                            continue;
                        }
                        else
                        {
                            Log($"❌ Falha na reconexão de {device.Name} após 10 tentativas");
                            break;
                        }
                    }

                    // Reset contador se estiver conectado
                    reconexoes = 0;
                    errosConsecutivos = 0;

                    // Ler RSSI
                    try
                    {
                        await device.UpdateRssiAsync();
                    }
                    catch (Exception ex)
                    {
                        Log($"Erro ao ler RSSI: {ex.Message}");
                        await Task.Delay(2000);
                        continue;
                    }

                    var rssi = device.Rssi;

                    // Obter tipo do dispositivo
                    var mac = device.Name?.Replace("LF_", "");
                    tipoDispositivo = await ObterTipoDispositivo(mac ?? "");

                    // Log apenas quando há mudança significativa
                    if (Math.Abs(rssi) % 5 < 2 || (DateTime.Now - ultimaLeitura).TotalSeconds > 10)
                    {
                        Log($"RSSI de {device.Name} ({tipoDispositivo}): {rssi} dBm");
                        ultimaLeitura = DateTime.Now;
                    }

                    // Enviar comando para o dispositivo
                    if (characteristics.TryGetValue(device.Id, out var caracteristica))
                    {
                        string comando = "0";
                        bool monitoramentoAtivo = Preferences.Get("MonitoramentoAtivo", true);

                        if (monitoramentoAtivo)
                        {
                            if (rssi < -100)
                            {
                                comando = "2";
                                Log($"🚨 ALERTA CRÍTICO: {tipoDispositivo}");

                                if (ultimoEstado != "critico")
                                {
                                    await EnviarNotificacao(tipoDispositivo, "critico", rssi);
                                }
                                ultimoEstado = "critico";

                                MainThread.BeginInvokeOnMainThread(() =>
                                {
                                    try { Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(1000)); }
                                    catch { }
                                });
                            }
                            else if (rssi < -85)
                            {
                                comando = "1";
                                Log($"⚠️ ALERTA MÉDIO: {tipoDispositivo}");

                                if (!notificacaoEnviada && ultimoEstado != "afastado")
                                {
                                    await EnviarNotificacao(tipoDispositivo, "afastado", rssi);
                                    notificacaoEnviada = true;
                                    ultimoEstado = "afastado";
                                }

                                MainThread.BeginInvokeOnMainThread(() =>
                                {
                                    try { Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500)); }
                                    catch { }
                                });
                            }
                            else
                            {
                                if (notificacaoEnviada || ultimoEstado == "afastado" || ultimoEstado == "critico")
                                {
                                    await EnviarNotificacao(tipoDispositivo, "recuperado", rssi);
                                    notificacaoEnviada = false;
                                    ultimoEstado = "normal";
                                }
                            }
                        }

                        await caracteristica.WriteAsync(Encoding.UTF8.GetBytes(comando));
                    }

                    // Disparar evento de atualização
                    DeviceStatusChanged?.Invoke(this, new DispositivoBleModel
                    {
                        DeviceGuid = device.Id,
                        Nome = device.Name,
                        Estado = "Conectado",
                        Rssi = rssi,
                        MacAddress = mac ?? "",
                        Tipo = tipoDispositivo
                    });

                    await Task.Delay(2000);
                }
                catch (Exception ex)
                {
                    Log($"Erro no monitoramento RSSI: {ex.Message}");
                    errosConsecutivos++;

                    if (errosConsecutivos > 5)
                    {
                        Log($"❌ Muitos erros consecutivos, a terminar monitorização de {device.Name}");
                        break;
                    }

                    await Task.Delay(3000);
                }
            }

            Log($"🏁 Monitorização de {device.Name} terminada");
        }
        // Adicionar este método para reconexão simplificada
        public async Task<bool> ReconectarAsync(IDevice device)
        {
            try
            {
                if (device.State == DeviceState.Connected)
                    return true;

                Log($"Tentando reconectar a {device.Name}...");
                await _adapter.ConnectToDeviceAsync(device);
                await Task.Delay(2000);

                if (device.State == DeviceState.Connected)
                {
                    // Restaurar characteristic
                    var service = await device.GetServiceAsync(SERVICE_UUID);
                    if (service != null)
                    {
                        var characteristic = await service.GetCharacteristicAsync(CHARACTERISTIC_UUID);
                        if (characteristic != null)
                        {
                            characteristics[device.Id] = characteristic;
                            await characteristic.StartUpdatesAsync();
                        }
                    }
                    Log($"✅ Reconectado a {device.Name}");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Log($"Erro na reconexão: {ex.Message}");
                return false;
            }
        }
        private async void OnDeviceDisconnected(object? sender, DeviceEventArgs e)
        {
            connectedDevices.Remove(e.Device.Id);
            characteristics.Remove(e.Device.Id);
            var mac = e.Device.Name?.Replace("LF_", "");
            var dispositivoId = await ObterDispositivoIdPorMac(mac ?? "");
            if (dispositivoId.HasValue && dispositivoId.Value > 0)
            {
                await RegistrarEvento("DESCONECTADO", dispositivoId);
                Log($"✅ Evento DESCONECTADO registado para {e.Device.Name}");
            }
            else
            {
                Log($"⚠️ Não foi possível registar evento DESCONECTADO para {e.Device.Name} - Dispositivo não encontrado");
            }
            Log("Desconectado: " + e.Device.Name);
            DeviceStatusChanged?.Invoke(this, new DispositivoBleModel
            {
                DeviceGuid = e.Device.Id,
                Nome = e.Device.Name,
                Estado = "Desconectado",
                Rssi = e.Device.Rssi,
                MacAddress = mac ?? ""
            });
        }
    }
}
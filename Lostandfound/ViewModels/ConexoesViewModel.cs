using System.Collections.ObjectModel;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace Lostandfound.ViewModels
{
    public partial class ConexoesViewModel : BaseViewModel
    {
        private readonly IBleService _bleService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<EventoConexaoModel> Eventos { get; } = new();

        public ConexoesViewModel(IBleService bleService, IDialogService dialogService)
        {
            Title = "Conexões";
            _bleService = bleService;
            _dialogService = dialogService;

            _bleService.DeviceStatusChanged += OnDeviceStatusChanged;
            _bleService.LogEvent += OnLogEvent;

            // Carregar eventos iniciais
            Task.Run(CarregarEventosIniciais);
        }

        private async Task CarregarEventosIniciais()
        {
            try
            {
                var client = new HttpClient();
                var token = Preferences.Get("AuthToken", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var response = await client.GetAsync("http://192.168.1.152:5153/api/eventos-ble/meus-eventos?limite=50");

                    if (response.IsSuccessStatusCode)
                    {
                        var eventosApi = await response.Content.ReadFromJsonAsync<List<EventoConexaoModel>>();

                        if (eventosApi != null)
                        {
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                Eventos.Clear();
                                foreach (var evento in eventosApi.OrderByDescending(e => e.Data))
                                {
                                    Eventos.Add(evento);
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar eventos: {ex.Message}");
                // Adicionar eventos de exemplo em caso de erro
                AdicionarEventosExemplo();
            }
        }

        private void AdicionarEventosExemplo()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Eventos.Clear();
                Eventos.Add(new EventoConexaoModel
                {
                    DispositivoNome = "LF_00EE2FA7DBCC",
                    DispositivoMac = "00EE2FA7DBCC",
                    Data = DateTime.Now.AddSeconds(-30),
                    TipoEvento = "CONECTADO",
                    Rssi = -52,
                    Descricao = "Conexão estabelecida"
                });
                Eventos.Add(new EventoConexaoModel
                {
                    DispositivoNome = "LF_CCDEE538BCD8",
                    DispositivoMac = "CCDEE538BCD8",
                    Data = DateTime.Now.AddSeconds(-45),
                    TipoEvento = "CONECTADO",
                    Rssi = -61,
                    Descricao = "Conexão estabelecida"
                });
                Eventos.Add(new EventoConexaoModel
                {
                    DispositivoNome = "Sistema",
                    Data = DateTime.Now.AddMinutes(-5),
                    TipoEvento = "INFO",
                    Descricao = "App iniciado"
                });
            });
        }

        private void OnDeviceStatusChanged(object? sender, DispositivoBleModel device)
        {
            if (device == null) return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    var evento = new EventoConexaoModel
                    {
                        DispositivoNome = device.Nome,
                        DispositivoMac = device.MacAddress,
                        Data = DateTime.Now,
                        TipoEvento = device.Estado,
                        Rssi = device.Rssi,
                        Descricao = $"Sinal: {device.Rssi} dBm"
                    };

                    Eventos.Insert(0, evento);

                    // Manter apenas últimos 100 eventos
                    while (Eventos.Count > 100)
                    {
                        Eventos.RemoveAt(Eventos.Count - 1);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao processar evento: {ex.Message}");
                }
            });
        }

        private void OnLogEvent(object? sender, string log)
        {
            if (string.IsNullOrEmpty(log)) return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    var evento = new EventoConexaoModel
                    {
                        DispositivoNome = "Sistema",
                        Data = DateTime.Now,
                        TipoEvento = "INFO",
                        Descricao = log
                    };

                    Eventos.Insert(0, evento);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao processar log: {ex.Message}");
                }
            });
        }
    }
}
using System.Collections.ObjectModel;
using System.Windows.Input;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
    public class LocalizarViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly IBleService _bleService;
        private readonly System.Timers.Timer _scanTimer;

        public ObservableCollection<DispositivoLocalizarModel> Dispositivos { get; } = new();
        public ICommand RefreshCommand { get; }

        public LocalizarViewModel(ApiService apiService, IBleService bleService)
        {
            _apiService = apiService;
            _bleService = bleService;
            RefreshCommand = new Command(async () => await AtualizarRssiAsync());


            _bleService.DeviceStatusChanged += (s, device) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    var item = Dispositivos.FirstOrDefault(d => d.MacAddress == device.MacAddress);
                    if (item != null)
                    {
                        item.Rssi = device.Rssi;
                    }
                });
            };

            // Carrega a lista de todos os dispositivos pareados
            Task.Run(CarregarDispositivosAsync);

            // Timer para atualizar RSSI a cada 10 segundos
            _scanTimer = new System.Timers.Timer(10000);
            _scanTimer.Elapsed += async (s, e) => await AtualizarRssiAsync();
            _scanTimer.Start();
        }

        private async Task CarregarDispositivosAsync()
        {
            try
            {
                var dispositivos = await _apiService.GetMyDevices();
                if (dispositivos == null) return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Dispositivos.Clear();
                    foreach (var d in dispositivos)
                    {
                        Dispositivos.Add(new DispositivoLocalizarModel
                        {
                            Nome = d.Nome,
                            MacAddress = d.MacAddress?.ToUpperInvariant(),
                            Rssi = 0
                        });
                    }
                    System.Diagnostics.Debug.WriteLine($"Localizar: carregados {Dispositivos.Count} dispositivos");
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar dispositivos: {ex.Message}");
            }
        }

        private async Task AtualizarRssiAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var macs = Dispositivos.Select(d => d.MacAddress).Where(m => !string.IsNullOrEmpty(m)).ToList();
                if (!macs.Any()) return;

                System.Diagnostics.Debug.WriteLine($"Localizar: a escanear MACs: {string.Join(", ", macs)}");

                // Faz scan rápido para obter RSSI dos dispositivos que estiverem ao alcance
                var devices = await _bleService.ScanForRssiAsync(macs, 3000);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    foreach (var device in devices)
                    {
                        // O nome do dispositivo BLE é "LF_<MAC>"
                        var macFromName = device.Name?.Replace("LF_", "").ToUpperInvariant();
                        if (string.IsNullOrEmpty(macFromName)) continue;

                        var item = Dispositivos.FirstOrDefault(d => d.MacAddress == macFromName);
                        if (item != null)
                        {
                            item.Rssi = device.Rssi;
                            System.Diagnostics.Debug.WriteLine($"RSSI atualizado: {item.Nome} = {item.Rssi} dBm");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"MAC não encontrado na lista: {macFromName}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao atualizar RSSI: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
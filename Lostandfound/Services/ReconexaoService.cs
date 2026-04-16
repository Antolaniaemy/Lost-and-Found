using System.Timers;

namespace Lostandfound.Services
{
    public class ReconexaoService
    {
        private readonly IBleService _bleService;
        private readonly System.Timers.Timer _timer;
        private bool _isReconnecting = false;

        public ReconexaoService(IBleService bleService)
        {
            _bleService = bleService;

            // Timer que tenta reconectar a cada 20 segundos
            _timer = new System.Timers.Timer(20000);
            _timer.Elapsed += async (sender, e) => await TentarReconexaoAsync();
            _timer.AutoReset = true;
        }

        public void Start()
        {
            var savedMacs = Preferences.Get("PairedDevices", "");
            if (!string.IsNullOrEmpty(savedMacs))
            {
                var macs = savedMacs.Split(',', StringSplitOptions.RemoveEmptyEntries);
                System.Diagnostics.Debug.WriteLine($"🔁 ReconexaoService: {macs.Length} dispositivos para monitorizar");
            }

            _timer.Start();
            System.Diagnostics.Debug.WriteLine("🔁 ReconexaoService iniciado");
        }

        public void Stop()
        {
            _timer.Stop();
            System.Diagnostics.Debug.WriteLine("🔁 ReconexaoService parado");
        }

        private async Task TentarReconexaoAsync()
        {
            if (_isReconnecting) return;

            var savedMacs = Preferences.Get("PairedDevices", "");
            if (string.IsNullOrEmpty(savedMacs)) return;

            var ble = Plugin.BLE.CrossBluetoothLE.Current;
            if (!ble.IsOn) return;

            _isReconnecting = true;

            try
            {
                System.Diagnostics.Debug.WriteLine("🔁 ReconexaoService: tentando reconectar...");
                await _bleService.TryAutoReconnectAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"🔁 Erro na reconexão: {ex.Message}");
            }
            finally
            {
                _isReconnecting = false;
            }
        }
    }
}
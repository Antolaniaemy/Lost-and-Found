using Plugin.BLE;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;

namespace Lostandfound.Services
{
    public class BluetoothMonitorService
    {
        private readonly IBleService _bleService;
        private readonly IBluetoothLE _ble;

        public BluetoothMonitorService(IBleService bleService)
        {
            _bleService = bleService;
            _ble = CrossBluetoothLE.Current;
        }

        public void StartMonitoring()
        {
            _ble.StateChanged += OnBluetoothStateChanged;
        }

        private async void OnBluetoothStateChanged(object? sender, BluetoothStateChangedArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"📱 Estado do Bluetooth mudou: {e.NewState}");

            if (e.NewState == BluetoothState.On)
            {
                System.Diagnostics.Debug.WriteLine("📱 Bluetooth ligado - tentando reconexão automática...");

                // Aguarda um pouco para o Bluetooth estabilizar
                await Task.Delay(3000);

                // Tenta reconectar
                await _bleService.TryAutoReconnectAsync();
            }
        }

        public void StopMonitoring()
        {
            _ble.StateChanged -= OnBluetoothStateChanged;
        }
    }
}
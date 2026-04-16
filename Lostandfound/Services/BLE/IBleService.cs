using Plugin.BLE.Abstractions.Contracts;
using Lostandfound.Models;

namespace Lostandfound.Services
{
    public interface IBleService
    {
        Task<List<IDevice>> ScanAsync();
        Task ConnectAsync(IDevice device);
        Task<bool> TryAutoReconnectAsync();
        Task<List<IDevice>> ScanForRssiAsync(List<string>? macs = null, int durationMs = 3000);

        event EventHandler<DispositivoBleModel> DeviceStatusChanged;
        event EventHandler<string>? LogEvent;
        event EventHandler<IDevice>? DeviceDiscovered;
    }
}
using Microsoft.Maui.Storage;

namespace Lostandfound.Services;

public static class DeviceService
{
    private const string DEVICE_KEY = "FixedDeviceId";

    public static async Task<string> GetDeviceIdAsync()
    {
        var existing = await SecureStorage.GetAsync(DEVICE_KEY);

        if (!string.IsNullOrEmpty(existing))
            return existing;

        var newId = Guid.NewGuid().ToString();

        await SecureStorage.SetAsync(DEVICE_KEY, newId);

        return newId;
    }
}
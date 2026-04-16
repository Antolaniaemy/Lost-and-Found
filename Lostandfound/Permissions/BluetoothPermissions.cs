using Microsoft.Maui.ApplicationModel;

public static class BluetoothPermissions
{
    public static async Task<bool> RequestAsync()
    {
        var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
            return false;

#if ANDROID
        await Permissions.RequestAsync<Permissions.Bluetooth>();
#endif

        return true;
    }
}
using Microsoft.Maui.ApplicationModel;

public static class BlePermissions
{
    public static async Task<bool> RequestAsync()
    {
        var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        return status == PermissionStatus.Granted;
    }
}
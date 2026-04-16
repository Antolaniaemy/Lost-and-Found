using Microsoft.Maui.ApplicationModel;

namespace Lostandfound.Services
{
    public class PermissionService
    {
        public async Task<bool> RequestCallPhonePermissionAsync()
        {
            try
            {
                // Primeiro pede permissão para telefonar
                var status = await Permissions.RequestAsync<Permissions.Phone>();
                System.Diagnostics.Debug.WriteLine($"Permissão de chamada: {status}");

                // Se não tiver permissão de estado do telefone, também pede (necessário para algumas versões)
                var readStateStatus = await Permissions.RequestAsync<Permissions.Phone>();

                return status == PermissionStatus.Granted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao pedir permissão: {ex.Message}");
                return false;
            }
        }

        public bool HasCallPhonePermission()
        {
            try
            {
                var status = Permissions.CheckStatusAsync<Permissions.Phone>().Result;
                return status == PermissionStatus.Granted;
            }
            catch
            {
                return false;
            }
        }
    }
}
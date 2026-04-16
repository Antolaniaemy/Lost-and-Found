using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Lostandfound.Services
{
    public class DialogService : IDialogService
    {
        public async Task ShowAlertAsync(string title, string message, string cancel)
        {
            try
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    // Aguardar um pouco para garantir que a UI está pronta
                    await Task.Delay(100);

                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert(title, message, cancel);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Alerta não mostrado (MainPage null): {title} - {message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao mostrar alerta: {ex.Message}");
            }
        }

        public async Task<bool> ShowConfirmationAsync(string title, string message, string accept, string cancel)
        {
            try
            {
                return await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    // Aguardar um pouco para garantir que a UI está pronta
                    await Task.Delay(100);

                    if (Application.Current?.MainPage != null)
                    {
                        return await Application.Current.MainPage.DisplayAlert(title, message, accept, cancel);
                    }

                    System.Diagnostics.Debug.WriteLine($"Confirmação não mostrada (MainPage null): {title}");
                    return false;
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao mostrar confirmação: {ex.Message}");
                return false;
            }
        }
    }
}
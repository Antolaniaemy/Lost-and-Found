using Lostandfound.Services;
using Lostandfound.Models;
using System.Net.Http.Json;

namespace Lostandfound.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;

        this.Opacity = 0;
        this.Loaded += async (s, e) => await this.FadeTo(1, 500, Easing.CubicOut);
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (sender is Button btn) await btn.ScaleTo(0.95, 100, Easing.CubicIn);
        try
        {
            string deviceId = await DeviceService.GetDeviceIdAsync();
            var user = await _apiService.Login(EmailEntry?.Text ?? "", PasswordEntry?.Text ?? "", deviceId);

            if (user == null)
            {
                await DisplayAlert("Erro", "Login inválido", "OK");
                if (sender is Button btn2) await btn2.ScaleTo(1, 100, Easing.CubicOut);
                return;
            }

            Preferences.Set("UserId", user.Id);
            Preferences.Set("UserName", user.FullName);
            Preferences.Set("UserEmail", user.Email);
            Preferences.Set("AuthToken", user.Token);
            await SecureStorage.SetAsync("UserPassword", PasswordEntry?.Text ?? "");

            // Tenta reconectar automaticamente após o login
            _ = Task.Run(async () =>
            {
                await Task.Delay(3000); // Aguarda a UI carregar
                var bleService = MauiProgram.Services?.GetService<IBleService>();
                if (bleService != null)
                {
                    await bleService.TryAutoReconnectAsync();
                }
            });

            await Shell.Current.GoToAsync("//HomePage");
            var reconexaoService = MauiProgram.Services?.GetService<ReconexaoService>();
            reconexaoService?.Start();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
        if (sender is Button btn3) await btn3.ScaleTo(1, 100, Easing.CubicOut);
    }

    private async void OnGoToRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
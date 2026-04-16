using System.Net.Http.Json;
using Lostandfound.Services;


namespace Lostandfound.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent ();
        this.Opacity = 0;
        this.Loaded += async (s, e) => await this.FadeTo(1, 500, Easing.CubicOut);
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        if (sender is Button btn) await btn.ScaleTo(0.95, 100, Easing.CubicIn);
        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            ResultLabel.Text = "As passwords não coincidem";
            return;
        }

        if (!int.TryParse(AgeEntry.Text, out int age))
        {
            ResultLabel.Text = "Idade inválida";
            return;
        }

        string deviceId = await DeviceService.GetDeviceIdAsync();

        var user = new
        {
            FullName = NameEntry.Text,
            Email = EmailEntry.Text,
            Password = PasswordEntry.Text,
            Username = UsernameEntry.Text,
            Gender = GenderPicker.SelectedItem?.ToString(),
            Age = age,
            Telefone = TelefoneEntry.Text,
            DeviceId = deviceId
            
        };

        try
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://192.168.1.152:5153");

            var response = await client.PostAsJsonAsync("/api/Auth/register", user);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Sucesso", "Conta criada!", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                ResultLabel.Text = await response.Content.ReadAsStringAsync();
            }
        }
        catch (Exception ex)
        {
            ResultLabel.Text = "Erro: " + ex.Message;
        }
        if (sender is Button btn2) await btn2.ScaleTo(1, 100, Easing.CubicOut);
    }
}

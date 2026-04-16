using System.Windows.Input;
using Lostandfound.Pages;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private string _welcomeMessage = string.Empty;

        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set => SetProperty(ref _welcomeMessage, value);
        }

        public ICommand GoToDispositivosCommand { get; }
        public ICommand GoToCartoesCommand { get; }
        public ICommand LogoutCommand { get; }

        public HomeViewModel()
        {
            WelcomeMessage = "Bem-vindo/a 👋";

            GoToDispositivosCommand = new Command(OnGoToDispositivos);
            GoToCartoesCommand = new Command(OnGoToCartoes);
            LogoutCommand = new Command(OnLogout);
        }

        private async void OnGoToDispositivos()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🔵 Navegando para DispositivosPage");
                await Shell.Current.GoToAsync("///DispositivosPage");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Erro: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void OnGoToCartoes()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🔵 Navegando para CartaoPage");
                await Shell.Current.GoToAsync("///CartaoPage");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Erro: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void OnLogout()
        {
            var confirm = await Application.Current.MainPage.DisplayAlert(
                "Sair",
                "Tem a certeza que deseja sair?",
                "Sim",
                "Não");

            if (confirm)
            {
                Preferences.Clear();
                SecureStorage.Remove("UserPassword");
                await Shell.Current.GoToAsync("///LoginPage");
            }
        }
    }
}
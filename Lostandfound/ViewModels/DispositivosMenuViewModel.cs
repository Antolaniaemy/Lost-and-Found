using System.Windows.Input;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
    public class DispositivosMenuViewModel : BaseViewModel
    {
        public ICommand GoToProcurarCommand { get; }
        public ICommand GoToConexoesCommand { get; }
        public ICommand GoToGerirCommand { get; }
        public ICommand GoToLocalizarCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand LogoutCommand { get; }

        public DispositivosMenuViewModel()
        {
            // Navegação igual à dos Documentos - SEM ///
            GoToProcurarCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("DispositivosListPage");
            });

            GoToConexoesCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("ConexoesPage");
            });

            GoToGerirCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("EditarDispositivosPage");
            });

            GoToLocalizarCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("LocalizarPage");
            });

            GoBackCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//HomePage");
            });

            LogoutCommand = new Command(async () =>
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
                    await Shell.Current.GoToAsync("//LoginPage");
                }
            });
        }
    }
}
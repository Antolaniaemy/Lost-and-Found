using Lostandfound.Pages;

namespace Lostandfound
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registrar rotas adicionais
            Routing.RegisterRoute("DispositivosListPage", typeof(DispositivosListPage));
            Routing.RegisterRoute("ConexoesPage", typeof(ConexoesPage));
            Routing.RegisterRoute("EditarDispositivosPage", typeof(EditarDispositivosPage));
            Routing.RegisterRoute("LocalizarPage", typeof(LocalizarPage));
            Routing.RegisterRoute("CartaoPage", typeof(CartaoPage));
            Routing.RegisterRoute("DocumentosPage", typeof(DocumentosPage));

            // Verificar se usuário está logado
            if (Preferences.ContainsKey("AuthToken"))
            {
                GoToAsync("//HomePage");
            }
            else
            {
                GoToAsync("//LoginPage");
            }
        }
    }
}
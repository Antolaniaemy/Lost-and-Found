using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class ConexoesPage : ContentPage
    {
        // CONSTRUTOR PADRÃO - É ISTO QUE ESTÁ FALTANDO!
        public ConexoesPage()
        {
            try
            {
                InitializeComponent();
                System.Diagnostics.Debug.WriteLine("ConexoesPage: Construtor padrão");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ConexoesPage: {ex.Message}");
            }
        }

        // Construtor com ViewModel (opcional)
        public ConexoesPage(ConexoesViewModel viewModel) : this()
        {
            try
            {
                BindingContext = viewModel;
                System.Diagnostics.Debug.WriteLine("ConexoesPage: Construtor com ViewModel");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ConexoesPage ViewModel: {ex.Message}");
            }
        }
    }
}
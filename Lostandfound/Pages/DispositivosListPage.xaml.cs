using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class DispositivosListPage : ContentPage
    {
        // CONSTRUTOR PADRÃO
        public DispositivosListPage()
        {
            try
            {
                InitializeComponent();
                System.Diagnostics.Debug.WriteLine("DispositivosListPage: Construtor padrão");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro DispositivosListPage: {ex.Message}");
            }
        }

        public DispositivosListPage(DispositivosListViewModel viewModel) : this()
        {
            try
            {
                BindingContext = viewModel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}
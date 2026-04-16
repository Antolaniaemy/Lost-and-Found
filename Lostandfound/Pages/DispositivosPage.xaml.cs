using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class DispositivosPage : ContentPage
    {
        // Construtor padrão (necessário para o XAML)
        public DispositivosPage()
        {
            InitializeComponent();
        }

        // Construtor com DI
        public DispositivosPage(DispositivosMenuViewModel viewModel) : this()
        {
            BindingContext = viewModel;
        }
    }
}
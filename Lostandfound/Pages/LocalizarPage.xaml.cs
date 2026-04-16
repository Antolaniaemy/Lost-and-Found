using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class LocalizarPage : ContentPage
    {
        public LocalizarPage(LocalizarViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class DocumentosPage : ContentPage
    {
        public DocumentosPage(DocumentosViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

            this.Opacity = 0;
            this.Loaded += async (s, e) => await this.FadeTo(1, 500, Easing.CubicOut);
        }
    }
}
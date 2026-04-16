using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class CartaoPage : ContentPage
    {
        public CartaoPage(CartoesViewModel viewModel)
        {
            try
            {
                InitializeComponent();
                BindingContext = viewModel;

                this.Opacity = 0;
                this.Loaded += async (s, e) => await this.FadeTo(1, 500, Easing.CubicOut);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro CartaoPage construtor: {ex.Message}");
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                if (BindingContext is CartoesViewModel viewModel)
                {
                    await Task.Delay(100);
                    viewModel.RefreshDocumentosCommand?.Execute(null);
                    await this.FadeTo(1, 500, Easing.CubicOut);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro OnAppearing CartaoPage: {ex.Message}");
            }
        }
    }
}
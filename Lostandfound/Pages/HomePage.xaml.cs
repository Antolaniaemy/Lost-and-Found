using Lostandfound.ViewModels;
using Microsoft.Maui.Controls;

namespace Lostandfound.Pages
{
    public partial class HomePage : ContentPage
    {
        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

            // Animar após a página carregar
            this.Loaded += OnPageLoaded;
        }

        private async void OnPageLoaded(object sender, EventArgs e)
        {
            await AnimarElementos();
        }

        private async Task AnimarElementos()
        {
            // Encontrar todos os elementos visíveis no layout principal
            var layout = this.FindByName<VerticalStackLayout>("MainLayout");
            if (layout == null) return;

            var elementos = new List<VisualElement>();

            // Percorrer todos os filhos do layout
            foreach (var child in layout.Children)
            {
                if (child is VisualElement visualElement)
                {
                    elementos.Add(visualElement);
                }
            }

            // Animar cada elemento em sequência
            for (int i = 0; i < elementos.Count; i++)
            {
                var elemento = elementos[i];
                elemento.Opacity = 0;
                elemento.TranslationY = 20;

                await Task.Delay(80); // delay entre elementos

                await Task.WhenAll(
                    elemento.FadeTo(1, 350, Easing.CubicOut),
                    elemento.TranslateTo(0, 0, 350, Easing.CubicOut)
                );
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Resetar animações quando voltar à página
            var layout = this.FindByName<VerticalStackLayout>("MainLayout");
            if (layout != null)
            {
                foreach (var child in layout.Children)
                {
                    if (child is VisualElement visualElement)
                    {
                        visualElement.Opacity = 0;
                        visualElement.TranslationY = 20;
                    }
                }
            }

            // Reanimar
            Task.Delay(50).ContinueWith(_ =>
            {
                MainThread.BeginInvokeOnMainThread(() => AnimarElementos());
            });
        }
    }
}
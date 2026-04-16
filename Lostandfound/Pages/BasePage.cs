using Microsoft.Maui.Controls;

namespace Lostandfound.Pages
{
    public abstract class BasePage : ContentPage
    {
        protected BasePage()
        {
            // Configurar animação de fade-in
            this.Opacity = 0;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Animar quando a página aparecer
            await this.FadeTo(1, 500, Easing.CubicOut);
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Resetar opacidade quando sair
            this.Opacity = 0;
        }

        // Método para animar botão ao clicar
        protected async void AnimateButton(Button button)
        {
            if (button == null) return;
            await button.ScaleTo(0.95, 100, Easing.CubicIn);
            await button.ScaleTo(1, 100, Easing.CubicOut);
        }

        // Método para animar entrada de elementos
        protected async Task AnimateElement(VisualElement element, int delayMs = 0)
        {
            if (element == null) return;

            element.Opacity = 0;
            element.TranslationY = 20;

            await Task.Delay(delayMs);
            await Task.WhenAll(
                element.FadeTo(1, 350, Easing.CubicOut),
                element.TranslateTo(0, 0, 350, Easing.CubicOut)
            );
        }
    }
}
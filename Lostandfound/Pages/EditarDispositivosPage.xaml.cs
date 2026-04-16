using Lostandfound.ViewModels;

namespace Lostandfound.Pages
{
    public partial class EditarDispositivosPage : ContentPage
    {
        public EditarDispositivosPage(EditarDispositivosViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        public EditarDispositivosPage() : this(null) { }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            System.Diagnostics.Debug.WriteLine("[GERIR] Página apareceu - forçando atualização");
            if (BindingContext is EditarDispositivosViewModel viewModel)
            {
                // Só carrega a lista da API quando a página aparece
                viewModel.RefreshCommand.Execute(null);
            }
        }
    }
}
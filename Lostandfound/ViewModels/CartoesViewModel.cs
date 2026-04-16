using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Windows.Input;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
	public class CartoesViewModel : BaseViewModel
	{
		private readonly ApiService _apiService;
		private readonly INfcService _nfcService;
		private string _linkPerfil = string.Empty;
		private bool _isWriting;
		private bool _documentosHabilitados;
		private DateTime _habilitacaoExpira;
		private string _tempoRestante = string.Empty;
		private ObservableCollection<DocumentoModel> _documentos = new();

		public string LinkPerfil
		{
			get => _linkPerfil;
			set => SetProperty(ref _linkPerfil, value);
		}

		public bool IsWriting
		{
			get => _isWriting;
			set => SetProperty(ref _isWriting, value);
		}

		public bool DocumentosHabilitados
		{
			get => _documentosHabilitados;
			set => SetProperty(ref _documentosHabilitados, value);
		}
        private string _telefone = string.Empty;
        public string Telefone
        {
            get => _telefone;
            set => SetProperty(ref _telefone, value);
        }
        public string TempoRestante
		{
			get => _tempoRestante;
			set => SetProperty(ref _tempoRestante, value);
		}

		public ObservableCollection<DocumentoModel> Documentos
		{
			get => _documentos;
			set => SetProperty(ref _documentos, value);
		}

		public ICommand GravarNoCartaoCommand { get; }
		public ICommand HabilitarDocumentosCommand { get; }
		public ICommand RefreshDocumentosCommand { get; }
		public ICommand GoToDocumentosCommand { get; }
		public ICommand RemoverDocumentoCommand { get; }
		public ICommand DownloadDocumentoCommand { get; }
		public ICommand GoBackCommand { get; }
        public ICommand GuardarTelefoneCommand { get; }

        public CartoesViewModel(ApiService apiService, INfcService nfcService)
		{
			Title = "Meu Cartão";
			_apiService = apiService;
			_nfcService = nfcService;

			var userId = Preferences.Get("UserId", 0);
			if (userId > 0)
			{
				LinkPerfil = $"http://192.168.1.152:5153/cartao/{userId}";
			}

			GravarNoCartaoCommand = new Command(async () => await GravarNoCartaoAsync());
			HabilitarDocumentosCommand = new Command(async () => await HabilitarDocumentosAsync());
			RefreshDocumentosCommand = new Command(async () => await CarregarDocumentosAsync());
			GoToDocumentosCommand = new Command(async () => await Shell.Current.GoToAsync("DocumentosPage"));
			RemoverDocumentoCommand = new Command<DocumentoModel>(async doc => await RemoverDocumentoAsync(doc));
			DownloadDocumentoCommand = new Command<DocumentoModel>(async doc => await DownloadDocumentoAsync(doc));
			GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
            GuardarTelefoneCommand = new Command(async () => await GuardarTelefoneAsync());
            Task.Run(CarregarDocumentosAsync);
            Task.Run(CarregarTelefoneAsync);
        }
        private async Task GuardarTelefoneAsync()
        {
            IsBusy = true;
            try
            {
                var sucesso = await _apiService.AtualizarTelefone(Telefone);
                if (sucesso)
                    await ShowAlertAsync("Sucesso", "Telefone atualizado!");
                else
                    await ShowAlertAsync("Erro", "Falha ao atualizar");
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Erro", ex.Message);
            }
            finally { IsBusy = false; }
        }

        private async Task CarregarTelefoneAsync()
        {
            try
            {
                var client = new HttpClient();
                var token = Preferences.Get("AuthToken", "");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var response = await client.GetAsync("http://192.168.1.152:5153/api/User/me");
                if (response.IsSuccessStatusCode)
                {
                    var user = await response.Content.ReadFromJsonAsync<UserTelefoneResponse>();
                    if (user != null)
                        Telefone = user.Telefone ?? "";
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Erro: {ex.Message}"); }
        }

        public class UserTelefoneResponse
        {
            public string? Telefone { get; set; }
        }
        private async Task ShowAlertAsync(string title, string message)
		{
			try
			{
				await MainThread.InvokeOnMainThreadAsync(async () =>
				{
					if (Application.Current?.MainPage != null)
					{
						await Application.Current.MainPage.DisplayAlert(title, message, "OK");
					}
				});
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Erro ao mostrar alerta: {ex.Message}");
			}
		}

		private async Task<bool> ShowConfirmationAsync(string title, string message)
		{
			try
			{
				return await MainThread.InvokeOnMainThreadAsync(async () =>
				{
					if (Application.Current?.MainPage != null)
					{
						return await Application.Current.MainPage.DisplayAlert(title, message, "Sim", "Não");
					}
					return false;
				});
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Erro ao mostrar confirmação: {ex.Message}");
				return false;
			}
		}

		private async Task CarregarDocumentosAsync()
		{
			try
			{
				var docs = await _apiService.GetDocumentosAsync();
				if (docs != null)
				{
					await MainThread.InvokeOnMainThreadAsync(() =>
					{
						Documentos.Clear();
						foreach (var doc in docs)
						{
							Documentos.Add(doc);
						}
					});
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Erro ao carregar documentos: {ex.Message}");
				await ShowAlertAsync("Erro", $"Falha ao carregar documentos: {ex.Message}");
			}
		}

		private async Task RemoverDocumentoAsync(DocumentoModel documento)
		{
			if (documento == null) return;

			var confirm = await ShowConfirmationAsync("Confirmar", $"Remover '{documento.Nome}'?");

			if (!confirm) return;

			try
			{
				var sucesso = await _apiService.RemoverDocumentoAsync(documento.Id);
				if (sucesso)
				{
					await CarregarDocumentosAsync();
					await ShowAlertAsync("Sucesso", "Documento removido!");
				}
				else
				{
					await ShowAlertAsync("Erro", "Falha ao remover documento");
				}
			}
			catch (Exception ex)
			{
				await ShowAlertAsync("Erro", ex.Message);
			}
		}

		private async Task DownloadDocumentoAsync(DocumentoModel documento)
		{
			try
			{
				string urlCompleta = documento.Url;
				if (!urlCompleta.StartsWith("http"))
				{
					urlCompleta = $"http://192.168.1.152:5153{urlCompleta}";
				}
				await MainThread.InvokeOnMainThreadAsync(async () =>
				{
					await Launcher.Default.OpenAsync(new Uri(urlCompleta));
				});
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Erro ao abrir documento: {ex.Message}");
				await ShowAlertAsync("Erro", ex.Message);
			}
		}

		private async Task HabilitarDocumentosAsync()
		{
			IsBusy = true;
			try
			{
				var response = await _apiService.HabilitarDocumentosAsync();
				if (response != null)
				{
					_habilitacaoExpira = response.ExpiraEm;
					DocumentosHabilitados = true;

					Application.Current?.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
					{
						var restante = _habilitacaoExpira - DateTime.Now;
						if (restante.TotalSeconds <= 0)
						{
							DocumentosHabilitados = false;
							TempoRestante = "Inativo";
							return false;
						}
						TempoRestante = $"Ativo por mais {restante.Seconds} segundos";
						return true;
					});

					await ShowAlertAsync("Sucesso",
						$"Documentos visíveis por 2 minutos!\n\n" +
						$"Quem ler o cartão verá os seus documentos.");
				}
			}
			catch (Exception ex)
			{
				await ShowAlertAsync("Erro", ex.Message);
			}
			finally
			{
				IsBusy = false;
			}
		}

		private async Task GravarNoCartaoAsync()
		{
			if (string.IsNullOrEmpty(LinkPerfil))
			{
				await ShowAlertAsync("Erro", "Link não disponível");
				return;
			}

			IsWriting = true;
			try
			{
				var resultado = await _nfcService.WriteUrlToTag(LinkPerfil);
				if (resultado)
				{
					await ShowAlertAsync("Sucesso", "Cartão gravado com sucesso!");
				}
				else
				{
					await ShowAlertAsync("Erro", "Falha ao gravar no cartão. Aproxime o cartão do telefone.");
				}
			}
			catch (Exception ex)
			{
				await ShowAlertAsync("Erro", ex.Message);
			}
			finally
			{
				IsWriting = false;
			}
		}
	}
}
using System.Collections.ObjectModel;
using System.Windows.Input;
using Lostandfound.Models;
using Lostandfound.Services;
using Lostandfound.ViewModels.Base;

namespace Lostandfound.ViewModels
{
	public class DocumentosViewModel : BaseViewModel
	{
		private readonly ApiService _apiService;
		private ObservableCollection<DocumentoModel> _documentos = new();
		private bool _isUploading;
		private string _novoDocumentoNome = string.Empty;
		private bool _isEditing;
		private DocumentoModel? _documentoEditando;

		public ObservableCollection<DocumentoModel> Documentos
		{
			get => _documentos;
			set => SetProperty(ref _documentos, value);
		}

		public bool IsUploading
		{
			get => _isUploading;
			set => SetProperty(ref _isUploading, value);
		}

		public string NovoDocumentoNome
		{
			get => _novoDocumentoNome;
			set => SetProperty(ref _novoDocumentoNome, value);
		}

		public bool IsEditing
		{
			get => _isEditing;
			set => SetProperty(ref _isEditing, value);
		}

		public ICommand UploadDocumentoCommand { get; }
		public ICommand DownloadDocumentoCommand { get; }
		public ICommand RemoverDocumentoCommand { get; }
		public ICommand EditarDocumentoCommand { get; }
		public ICommand RefreshCommand { get; }

		public DocumentosViewModel(ApiService apiService)
		{
			_apiService = apiService;

			UploadDocumentoCommand = new Command(async () => await UploadDocumentoAsync());
			DownloadDocumentoCommand = new Command<DocumentoModel>(async doc => await DownloadDocumentoAsync(doc));
			RemoverDocumentoCommand = new Command<DocumentoModel>(async doc => await RemoverDocumentoAsync(doc));
			EditarDocumentoCommand = new Command<DocumentoModel>(async doc => await EditarDocumentoAsync(doc));
			RefreshCommand = new Command(async () => await CarregarDocumentosAsync());

			Task.Run(CarregarDocumentosAsync);
		}

		private async Task CarregarDocumentosAsync()
		{
			IsBusy = true;
			try
			{
				var docs = await _apiService.GetDocumentosAsync();

				if (docs != null)
				{
					Documentos.Clear();
					foreach (var doc in docs)
					{
						System.Diagnostics.Debug.WriteLine($"📄 Documento: {doc.Nome} - URL: {doc.Url}");
						Documentos.Add(doc);
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Erro: {ex.Message}");
				await ShowAlertAsync("Erro", $"Falha ao carregar documentos: {ex.Message}");
			}
			finally
			{
				IsBusy = false;
			}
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

		private async Task UploadDocumentoAsync()
		{
			if (string.IsNullOrEmpty(NovoDocumentoNome))
			{
				await ShowAlertAsync("Erro", "Digite um nome para o documento");
				return;
			}

			IsUploading = true;
			try
			{
				System.Diagnostics.Debug.WriteLine("📄 [Upload] A selecionar ficheiro...");

				FileResult? result = null;
				await MainThread.InvokeOnMainThreadAsync(async () =>
				{
					try
					{
						result = await FilePicker.PickAsync(new PickOptions
						{
							PickerTitle = "Selecione um documento",
							FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
							{
								{ DevicePlatform.Android, new[] { "application/pdf", "image/jpeg", "image/png" } },
								{ DevicePlatform.iOS, new[] { "com.adobe.pdf", "public.jpeg", "public.png" } }
							})
						});
					}
					catch (Exception ex)
					{
						System.Diagnostics.Debug.WriteLine($"Erro no FilePicker: {ex.Message}");
						throw;
					}
				});

				if (result == null)
				{
					System.Diagnostics.Debug.WriteLine("📄 [Upload] Utilizador cancelou a seleção");
					return;
				}

				System.Diagnostics.Debug.WriteLine($"📄 [Upload] Ficheiro selecionado: {result.FileName}");

				var sucesso = await _apiService.UploadDocumentoAsync(result, NovoDocumentoNome);

				if (sucesso)
				{
					await CarregarDocumentosAsync();
					NovoDocumentoNome = string.Empty;
					await ShowAlertAsync("Sucesso", "Documento enviado!");
					System.Diagnostics.Debug.WriteLine("✅ [Upload] Documento enviado com sucesso");
				}
				else
				{
					await ShowAlertAsync("Erro", "Falha ao enviar documento");
					System.Diagnostics.Debug.WriteLine("❌ [Upload] Falha ao enviar documento");
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"❌ [Upload] Exceção: {ex.Message}");
				await ShowAlertAsync("Erro", $"Falha ao enviar documento: {ex.Message}");
			}
			finally
			{
				IsUploading = false;
			}
		}

		private async Task DownloadDocumentoAsync(DocumentoModel documento)
		{
			try
			{
				System.Diagnostics.Debug.WriteLine($"📄 A abrir documento: {documento.Nome} - URL: {documento.Url}");

				string urlCompleta = documento.Url;
				if (!urlCompleta.StartsWith("http"))
				{
					urlCompleta = $"http://192.168.1.152:5153{documento.Url}";
				}

				System.Diagnostics.Debug.WriteLine($"📄 URL completa: {urlCompleta}");

				await MainThread.InvokeOnMainThreadAsync(async () =>
				{
					await Launcher.Default.OpenAsync(new Uri(urlCompleta));
				});
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"❌ Erro ao abrir: {ex.Message}");
				await ShowAlertAsync("Erro", $"Não foi possível abrir o documento: {ex.Message}");
			}
		}

		private async Task RemoverDocumentoAsync(DocumentoModel documento)
		{
			var confirm = await ShowConfirmationAsync("Confirmar", $"Remover {documento.Nome}?");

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

		private async Task EditarDocumentoAsync(DocumentoModel documento)
		{
			if (documento == null) return;

			_documentoEditando = documento;

			string? novoNome = null;
			await MainThread.InvokeOnMainThreadAsync(async () =>
			{
				novoNome = await Application.Current.MainPage.DisplayPromptAsync(
					"Editar nome",
					"Digite o novo nome do documento:",
					"Guardar",
					"Cancelar",
					placeholder: documento.Nome,
					maxLength: 100);
			});

			if (string.IsNullOrWhiteSpace(novoNome) || novoNome == documento.Nome)
				return;

			IsEditing = true;
			try
			{
				var sucesso = await _apiService.AtualizarDocumentoAsync(documento.Id, novoNome);
				if (sucesso)
				{
					documento.Nome = novoNome;
					var index = Documentos.IndexOf(documento);
					if (index >= 0)
					{
						Documentos[index] = documento;
					}
					await ShowAlertAsync("Sucesso", "Nome atualizado!");
				}
				else
				{
					await ShowAlertAsync("Erro", "Falha ao atualizar nome");
				}
			}
			catch (Exception ex)
			{
				await ShowAlertAsync("Erro", ex.Message);
			}
			finally
			{
				IsEditing = false;
			}
		}
	}
}
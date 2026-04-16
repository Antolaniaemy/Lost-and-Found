using System.Net.Http.Headers;
using System.Net.Http.Json;
using Lostandfound.Models;

namespace Lostandfound.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://192.168.1.152:5153/");
        }

        private void AddAuthHeader()
        {
            var token = Preferences.Get("AuthToken", "");
            System.Diagnostics.Debug.WriteLine($"🔑 [API] Token guardado: {(string.IsNullOrEmpty(token) ? "VAZIO" : token)}");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("⚠️ [API] Token VAZIO! Faça login novamente.");
            }
        }

        // ==================== AUTENTICAÇÃO ====================
        public async Task<UserResponse?> Login(string email, string password, string deviceId)
        {
            var loginData = new { Email = email, Password = password, DeviceId = deviceId };
            var response = await _httpClient.PostAsJsonAsync("/api/Auth/login", loginData);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserResponse>();
            }
            return null;
        }

        // ==================== BLE ====================
        public async Task<List<DispositivoPareadoModel>?> GetMyDevices()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync("/api/Ble/my");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<DispositivoPareadoModel>>();
            }
            return null;
        }

        public async Task<bool> BindDevice(string nome, string macAddress, string deviceType = "Tracker", string tipo = "Desconhecido")
        {
            AddAuthHeader();
            var request = new { Nome = nome, MacAddress = macAddress, DeviceType = deviceType, Tipo = tipo };
            var response = await _httpClient.PostAsJsonAsync("/api/Ble/bind", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveDevice(int deviceId)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync($"/api/Ble/{deviceId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RegistrarEvento(string tipo, int? dispositivoId = null, int? rssi = null, string? descricao = null)
        {
            AddAuthHeader();
            var evento = new
            {
                Tipo = tipo,
                DispositivoBLEId = dispositivoId,
                Rssi = rssi,
                Descricao = descricao
            };
            var response = await _httpClient.PostAsJsonAsync("/api/eventos-ble", evento);
            return response.IsSuccessStatusCode;
        }

        // ==================== CARTÕES ====================
        public async Task<List<CartaoModel>?> GetCartoesAsync()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync("/api/cartoes");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<CartaoModel>>();
            }
            return null;
        }

        public async Task<bool> RegistrarCartaoGravado(string linkPerfil)
        {
            AddAuthHeader();
            var request = new { LinkPerfil = linkPerfil };
            var response = await _httpClient.PostAsJsonAsync("/api/cartao-fisico/registrar-gravacao", request);
            return response.IsSuccessStatusCode;
        }

        // ==================== DOCUMENTOS ====================
        public async Task<List<DocumentoModel>?> GetDocumentosAsync()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync("/api/documento");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<DocumentoModel>>();
            }
            return null;
        }

        public async Task<bool> UploadDocumentoAsync(FileResult file, string nome)
        {
            AddAuthHeader();

            System.Diagnostics.Debug.WriteLine($"📡 [API] Upload iniciado - File: {file.FileName}, Nome: {nome}");

            try
            {
                using var stream = await file.OpenReadAsync();
                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(stream);

                // IMPORTANTE: Usar "File" e "Nome" como na API
                content.Add(streamContent, "\"File\"", $"\"{file.FileName}\"");
                content.Add(new StringContent($"\"{nome}\""), "\"Nome\"");

                // Log do token
                var token = Preferences.Get("AuthToken", "");
                System.Diagnostics.Debug.WriteLine($"🔑 [API] Token: {(string.IsNullOrEmpty(token) ? "VAZIO" : token.Substring(0, Math.Min(20, token.Length)) + "...")}");

                var response = await _httpClient.PostAsync("/api/documento/upload", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"📡 [API] Status: {(int)response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"📡 [API] Resposta: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine("✅ [API] Upload bem-sucedido");
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"❌ [API] Erro: {responseContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ [API] Exceção: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"📚 [API] StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> RemoverDocumentoAsync(int documentoId)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync($"/api/documento/{documentoId}");
            return response.IsSuccessStatusCode;
        }

        // ==================== CARTÃO PÚBLICO ====================
        public async Task<TokenHabilitacaoModel?> HabilitarDocumentosAsync()
        {
            AddAuthHeader();
            var response = await _httpClient.PostAsync("/api/cartaopublico/habilitar", null);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TokenHabilitacaoModel>();
            }
            return null;
        }
        public async Task<bool> AtualizarDocumentoAsync(int documentoId, string novoNome)
        {
            AddAuthHeader();
            var request = new { Nome = novoNome };
            var response = await _httpClient.PutAsJsonAsync($"/api/documento/{documentoId}", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AtualizarTelefone(string telefone)
        {
            AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync("/api/User/telefone", new { Telefone = telefone });
            return response.IsSuccessStatusCode;
        }


    }
}
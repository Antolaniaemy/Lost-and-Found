using Microsoft.Maui.Storage;
using Lostandfound.Services;
using Lostandfound.Pages;
using System.Runtime.InteropServices;

namespace Lostandfound
{
    public partial class App : Application
    {
        private ReconexaoService? _reconexaoService;

        public App(IServiceProvider serviceProvider)
        {
            try
            {
                // Tratamento de exceções não tratadas
                AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                {
                    var ex = (Exception)e.ExceptionObject;
                    System.Diagnostics.Debug.WriteLine($"🔥 UNHANDLED EXCEPTION: {ex.Message}");
                };

                TaskScheduler.UnobservedTaskException += (s, e) =>
                {
                    System.Diagnostics.Debug.WriteLine($"🔥 UNOBSERVED TASK EXCEPTION: {e.Exception.Message}");
                    e.SetObserved();
                };

                InitializeComponent();
                MainPage = new AppShell();

                // Iniciar serviço de reconexão automática
                _reconexaoService = serviceProvider.GetService<ReconexaoService>();
                if (_reconexaoService != null)
                {
                    _reconexaoService.Start();
                    System.Diagnostics.Debug.WriteLine("✅ ReconexaoService iniciado");
                }

                // Adicionar animação de botão
                AdicionarEstiloBotaoAnimado();

                // Navega para HomePage se estiver logado
                if (Preferences.ContainsKey("AuthToken"))
                {
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        try
                        {
                            await Shell.Current.GoToAsync("//HomePage");

                            // Tenta reconectar automaticamente após navegar
                            await Task.Delay(2000);
                            var bleService = serviceProvider.GetService<IBleService>();
                            if (bleService != null)
                            {
                                await bleService.TryAutoReconnectAsync();
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Erro navegação: {ex.Message}");
                        }
                    });
                }
            }
            catch (COMException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro COM: {ex.Message}");
                try
                {
                    var apiService = serviceProvider.GetService<ApiService>();
                    MainPage = new NavigationPage(new LoginPage(apiService!));
                }
                catch
                {
                    MainPage = new ContentPage
                    {
                        Content = new Label { Text = "Erro ao iniciar", TextColor = Colors.Red }
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro geral: {ex.Message}");
                MainPage = new ContentPage
                {
                    Content = new Label { Text = $"Erro: {ex.Message}", TextColor = Colors.Red }
                };
            }
        }

        private void AdicionarEstiloBotaoAnimado()
        {
            try
            {
                if (Application.Current == null) return;

                if (Application.Current.Resources == null)
                {
                    Application.Current.Resources = new ResourceDictionary();
                }

                var buttonStyle = new Style(typeof(Button))
                {
                    Triggers = {
                        new Trigger(typeof(Button))
                        {
                            Property = Button.IsPressedProperty,
                            Value = true,
                            Setters = {
                                new Setter { Property = Button.ScaleProperty, Value = 0.96 }
                            }
                        }
                    }
                };

                Application.Current.Resources["ButtonAnimation"] = buttonStyle;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao adicionar estilo do botão: {ex.Message}");
            }
        }

        protected override void OnStart()
        {
            base.OnStart();
            System.Diagnostics.Debug.WriteLine("📱 App iniciada");

            // Reiniciar serviço de reconexão quando a app inicia
            _reconexaoService?.Start();
        }

        protected override void OnSleep()
        {
            base.OnSleep();
            System.Diagnostics.Debug.WriteLine("📱 App em background");
            // Não parar o serviço - continua em background
        }

        protected override async void OnResume()
        {
            base.OnResume();
            System.Diagnostics.Debug.WriteLine("📱 App retomada");
            var pairedDevices = Preferences.Get("PairedDevices", "");
            System.Diagnostics.Debug.WriteLine($"📱 Dispositivos pareados: {pairedDevices}");

            // Forçar reconexão imediata ao voltar do background
            await Task.Run(async () =>
            {
                await Task.Delay(1000);
                if (Preferences.ContainsKey("AuthToken"))
                {
                    var bleService = MauiProgram.Services?.GetService<IBleService>();
                    if (bleService != null)
                    {
                        await bleService.TryAutoReconnectAsync();
                    }

                    // Reiniciar serviço de reconexão
                    _reconexaoService?.Start();
                }
            });
        }
    }
}
using Microsoft.Extensions.Logging;
using Lostandfound.ViewModels;
using Lostandfound.Pages;
using Lostandfound.Services;
using CommunityToolkit.Maui;

namespace Lostandfound
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; } = null!;

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                 .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Serviços
            builder.Services.AddSingleton<IBleService, BleService>();
            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<PermissionService>();
            builder.Services.AddSingleton<ReconexaoService>();

#if ANDROID
            builder.Services.AddSingleton<IAlarmeRssiService, Lostandfound.Platforms.Android.AlarmeRssiServiceAndroid>();
            builder.Services.AddSingleton<IChamadaService, Lostandfound.Platforms.Android.ChamadaServiceAndroid>();
            builder.Services.AddSingleton<INfcService, Lostandfound.Platforms.Android.NfcServiceAndroid>();
#else
            builder.Services.AddSingleton<IAlarmeRssiService, DummyAlarmeService>();
            builder.Services.AddSingleton<IChamadaService, DummyChamadaService>();
            builder.Services.AddSingleton<INfcService, DummyNfcService>();
#endif
            builder.Services.AddSingleton<NfcService>();

            // ViewModels
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<CartoesViewModel>();
            builder.Services.AddTransient<DispositivosListViewModel>();
            builder.Services.AddTransient<ConexoesViewModel>();
            builder.Services.AddTransient<EditarDispositivosViewModel>();
            builder.Services.AddTransient<LocalizarViewModel>();
            builder.Services.AddTransient<DocumentosViewModel>();
            builder.Services.AddTransient<DispositivosMenuViewModel>(); // 👈 ADICIONAR ESTA LINHA

            // Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<CartaoPage>();
            builder.Services.AddTransient<DispositivosListPage>();
            builder.Services.AddTransient<ConexoesPage>();
            builder.Services.AddTransient<EditarDispositivosPage>();
            builder.Services.AddTransient<DispositivosPage>();
            builder.Services.AddTransient<LocalizarPage>();
            builder.Services.AddTransient<DocumentosPage>();

            // Logging
            builder.Logging.AddDebug();

            var app = builder.Build();
            Services = app.Services;
            return app;
        }
    }
}
using Android.Content;
using Android.Net;
using Lostandfound.Services;
using AndroidApp = Android.App.Application;
using Uri = Android.Net.Uri;

[assembly: Dependency(typeof(Lostandfound.Platforms.Android.ChamadaServiceAndroid))]

namespace Lostandfound.Platforms.Android
{
    public class ChamadaServiceAndroid : IChamadaService
    {
        public void FazerChamada(string numero)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"📞 ChamadaService: Tentando ligar para {numero}");

                var context = AndroidApp.Context;
                var uri = Uri.Parse("tel:" + numero);
                var intent = new Intent(Intent.ActionCall, uri);
                intent.SetFlags(ActivityFlags.NewTask);
                context.StartActivity(intent);

                System.Diagnostics.Debug.WriteLine($"✅ ChamadaService: Intent iniciada para {numero}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ ChamadaService: Erro ao fazer chamada: {ex.Message}");
            }
        }
    }
}
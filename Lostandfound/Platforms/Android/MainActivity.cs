using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Nfc;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Lostandfound.Platforms.Android;

namespace Lostandfound
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
        ConfigChanges.UiMode | ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    [IntentFilter(new[] { NfcAdapter.ActionTechDiscovered, NfcAdapter.ActionTagDiscovered },
        Categories = new[] { Intent.CategoryDefault })]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            HandleIntent(Intent);
            if (ContextCompat.CheckSelfPermission(this, Android.Manifest.Permission.ReadExternalStorage) != Permission.Granted)
            {
                ActivityCompat.RequestPermissions(this, new[] { Android.Manifest.Permission.ReadExternalStorage }, 100);
            }
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            HandleIntent(intent);
        }

        private void HandleIntent(Intent? intent)
        {
            if (intent != null && (intent.Action == NfcAdapter.ActionTechDiscovered ||
                                    intent.Action == NfcAdapter.ActionTagDiscovered))
            {
                System.Diagnostics.Debug.WriteLine($"🔵 NFC: Tag detectada!");
                NfcServiceAndroid.Instance?.OnTagDiscovered(intent);
            }
        }
    }
}
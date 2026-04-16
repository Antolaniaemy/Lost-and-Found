using Android.App;
using Android.Content;
using Android.Nfc;
using Android.Nfc.Tech;
using Lostandfound.Services;
using System.Text;
using AndroidApp = Android.App.Application;
using Application = Microsoft.Maui.Controls.Application;

[assembly: Dependency(typeof(Lostandfound.Platforms.Android.NfcServiceAndroid))]

namespace Lostandfound.Platforms.Android
{
    public class NfcServiceAndroid : INfcService
    {
        private static NfcServiceAndroid? _instance;
        private string _urlToWrite = string.Empty;
        private TaskCompletionSource<bool>? _writeTcs;
        private bool _isWaitingForTag = false;

        public NfcServiceAndroid()
        {
            _instance = this;
            EnableForegroundDispatch();
        }

        public static NfcServiceAndroid? Instance => _instance;

        public void EnableForegroundDispatch()
        {
            var activity = Platform.CurrentActivity;
            var nfcAdapter = NfcAdapter.GetDefaultAdapter(activity);

            if (nfcAdapter != null && activity != null)
            {
                var pendingIntent = PendingIntent.GetActivity(activity, 0,
                    new Intent(activity, activity.Class), PendingIntentFlags.Immutable);

                var intentFilters = new[] { new IntentFilter(NfcAdapter.ActionTechDiscovered) };
                var techLists = new[] { new[] { typeof(Ndef).Name } };

                nfcAdapter.EnableForegroundDispatch(activity, pendingIntent, intentFilters, techLists);
            }
        }

        public bool IsNfcAvailable()
        {
            var activity = Platform.CurrentActivity;
            var nfcAdapter = NfcAdapter.GetDefaultAdapter(activity);
            return nfcAdapter != null && nfcAdapter.IsEnabled;
        }

        public async Task<bool> WriteUrlToTag(string url)
        {
            if (!IsNfcAvailable())
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Application.Current.MainPage.DisplayAlert("NFC", "Ative o NFC nas definições do telefone", "OK");
                });
                return false;
            }

            _urlToWrite = url;
            _writeTcs = new TaskCompletionSource<bool>();
            _isWaitingForTag = true;

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Application.Current.MainPage.DisplayAlert("NFC",
                    "1. Toque em OK\n2. Encoste o cartão na parte de trás do telefone", "OK");
            });

            var timeout = Task.Delay(30000);
            var completed = await Task.WhenAny(_writeTcs.Task, timeout);

            _isWaitingForTag = false;

            if (completed == timeout)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Application.Current.MainPage.DisplayAlert("Erro",
                        "Tempo limite. Certifique-se que:\n- NFC está ativo\n- O cartão é NTAG216\n- Encostou o cartão na parte de trás", "OK");
                });
                return false;
            }

            return await _writeTcs.Task;
        }

        public async Task<string?> ReadUrlFromTag()
        {
            // Implementação similar para leitura
            return null;
        }

        public void OnTagDiscovered(Intent intent)
        {
            if (!_isWaitingForTag) return;

            try
            {
                var tag = intent.GetParcelableExtra(NfcAdapter.ExtraTag) as Tag;
                if (tag != null && _writeTcs != null)
                {
                    var uri = global::Android.Net.Uri.Parse(_urlToWrite);
                    var record = NdefRecord.CreateUri(uri);
                    var message = new NdefMessage(new[] { record });

                    var ndef = Ndef.Get(tag);
                    if (ndef != null)
                    {
                        ndef.Connect();
                        if (ndef.IsWritable && ndef.MaxSize >= message.ToByteArray().Length)
                        {
                            ndef.WriteNdefMessage(message);
                            _writeTcs.TrySetResult(true);
                            System.Diagnostics.Debug.WriteLine("✅ NFC: Gravado com sucesso!");
                        }
                        else
                        {
                            _writeTcs.TrySetResult(false);
                            System.Diagnostics.Debug.WriteLine("❌ NFC: Cartão não é writable ou espaço insuficiente");
                        }
                        ndef.Close();
                    }
                    else
                    {
                        _writeTcs.TrySetResult(false);
                        System.Diagnostics.Debug.WriteLine("❌ NFC: Tag não suporta NDEF");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ NFC: Erro - {ex.Message}");
                _writeTcs?.TrySetResult(false);
            }
        }
    }
}
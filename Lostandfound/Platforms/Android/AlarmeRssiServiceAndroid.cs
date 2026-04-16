using Android.Content;
using Android.Hardware.Camera2;
using Android.Media;
using Android.OS;
using Lostandfound.Services;
using AndroidApp = Android.App.Application;
using Uri = Android.Net.Uri;

[assembly: Dependency(typeof(Lostandfound.Platforms.Android.AlarmeRssiServiceAndroid))]

namespace Lostandfound.Platforms.Android
{
    public class AlarmeRssiServiceAndroid : IAlarmeRssiService
    {
        private MediaPlayer? _mediaPlayer;
        private CancellationTokenSource? _vibracaoCts;
        private CancellationTokenSource? _flashCts;
        private CameraManager? _cameraManager;
        private string? _cameraId;
        private readonly object _lock = new object();

        public AlarmeRssiServiceAndroid()
        {
            var context = AndroidApp.Context;
            _cameraManager = (CameraManager)context.GetSystemService(Context.CameraService);
            if (_cameraManager != null && _cameraManager.GetCameraIdList().Length > 0)
                _cameraId = _cameraManager.GetCameraIdList()[0];
        }

        public void IniciarAlarme()
        {
            PararAlarme();

            var context = AndroidApp.Context;

            // Tenta usar som personalizado
            try
            {
                var uri = Uri.Parse("android.resource://" + context.PackageName + "/" + Resource.Raw.alarme);
                _mediaPlayer = MediaPlayer.Create(context, uri);
                if (_mediaPlayer != null)
                {
                    var audioAttributes = new AudioAttributes.Builder()
                        .SetUsage(AudioUsageKind.Alarm)
                        .SetContentType(AudioContentType.Sonification)
                        .Build();
                    _mediaPlayer.SetAudioAttributes(audioAttributes);
                    _mediaPlayer.SetVolume(1.0f, 1.0f);
                    _mediaPlayer.Looping = true;
                    _mediaPlayer.Start();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar som personalizado: {ex.Message}");

                // Fallback: som de sistema
                try
                {
                    var uri = RingtoneManager.GetDefaultUri(RingtoneType.Alarm);
                    _mediaPlayer = MediaPlayer.Create(context, uri);
                    if (_mediaPlayer != null)
                    {
                        var audioAttributes = new AudioAttributes.Builder()
                            .SetUsage(AudioUsageKind.Alarm)
                            .SetContentType(AudioContentType.Sonification)
                            .Build();
                        _mediaPlayer.SetAudioAttributes(audioAttributes);
                        _mediaPlayer.SetVolume(1.0f, 1.0f);
                        _mediaPlayer.Looping = true;
                        _mediaPlayer.Start();
                    }
                }
                catch (Exception ex2)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao carregar som de sistema: {ex2.Message}");
                }
            }

            // Criar novos tokens
            lock (_lock)
            {
                _vibracaoCts = new CancellationTokenSource();
                _flashCts = new CancellationTokenSource();
            }

            // Vibração contínua
            var vibracaoToken = _vibracaoCts.Token;
            _ = Task.Run(async () =>
            {
                while (!vibracaoToken.IsCancellationRequested)
                {
                    try
                    {
                        Vibration.Default.Vibrate(500);
                        await Task.Delay(1000, vibracaoToken);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Erro na vibração: {ex.Message}");
                        break;
                    }
                }
            }, vibracaoToken);

            // Flash piscando
            if (_cameraManager != null && _cameraId != null)
            {
                var flashToken = _flashCts.Token;
                _ = Task.Run(async () =>
                {
                    while (!flashToken.IsCancellationRequested)
                    {
                        try
                        {
                            _cameraManager.SetTorchMode(_cameraId, true);
                            await Task.Delay(500, flashToken);
                            _cameraManager.SetTorchMode(_cameraId, false);
                            await Task.Delay(500, flashToken);
                        }
                        catch (TaskCanceledException)
                        {
                            break;
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Flash error: {ex.Message}");
                            break;
                        }
                    }
                }, flashToken);
            }
        }

        public void PararAlarme()
        {
            lock (_lock)
            {
                if (_vibracaoCts != null)
                {
                    try { _vibracaoCts.Cancel(); } catch (ObjectDisposedException) { }
                    try { _vibracaoCts.Dispose(); } catch (ObjectDisposedException) { }
                    _vibracaoCts = null;
                }

                if (_flashCts != null)
                {
                    try { _flashCts.Cancel(); } catch (ObjectDisposedException) { }
                    try { _flashCts.Dispose(); } catch (ObjectDisposedException) { }
                    _flashCts = null;
                }
            }

            if (_mediaPlayer != null && _mediaPlayer.IsPlaying)
            {
                try
                {
                    _mediaPlayer.Stop();
                    _mediaPlayer.Release();
                    _mediaPlayer = null;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao parar som: {ex.Message}");
                }
            }

            if (_cameraManager != null && _cameraId != null)
            {
                try
                {
                    _cameraManager.SetTorchMode(_cameraId, false);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao desligar flash: {ex.Message}");
                }
            }
        }
    }
}
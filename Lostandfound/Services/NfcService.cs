namespace Lostandfound.Services
{
    public class NfcService : INfcService
    {
        private readonly INfcService _impl;

        public NfcService()
        {
            _impl = MauiProgram.Services?.GetService<INfcService>()
                ?? throw new Exception("NfcService não implementado na plataforma");
        }

        public bool IsNfcAvailable() => _impl.IsNfcAvailable();
        public async Task<bool> WriteUrlToTag(string url) => await _impl.WriteUrlToTag(url);
        public async Task<string?> ReadUrlFromTag() => await _impl.ReadUrlFromTag();
    }
}
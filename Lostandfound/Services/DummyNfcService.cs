namespace Lostandfound.Services
{
    public class DummyNfcService : INfcService
    {
        public bool IsNfcAvailable() => false;
        public Task<bool> WriteUrlToTag(string url) => Task.FromResult(false);
        public Task<string?> ReadUrlFromTag() => Task.FromResult<string?>(null);
    }
}
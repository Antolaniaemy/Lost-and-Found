namespace Lostandfound.Services
{
    public interface INfcService
    {
        bool IsNfcAvailable();
        Task<bool> WriteUrlToTag(string url);
        Task<string?> ReadUrlFromTag();
    }
}
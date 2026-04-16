namespace Lostandfound.Services
{
    public class DummyChamadaService : IChamadaService
    {
        public void FazerChamada(string numero)
        {
            System.Diagnostics.Debug.WriteLine($"Dummy: Chamada para {numero} (não suportado nesta plataforma)");
        }
    }
}
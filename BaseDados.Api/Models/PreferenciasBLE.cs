namespace BaseDados.Api.Models {
public class PreferenciasBLE
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int RssiLimite { get; set; } // ex: -85
    public int TempoPerdaSegundos { get; set; } // ex: 15

    public bool AlertaCriticoAtivo { get; set; }
}
}
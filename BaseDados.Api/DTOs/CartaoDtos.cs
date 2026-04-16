namespace BaseDados.Api.DTOs;

public class CriarCartaoVirtualDto
{
    public string Nome { get; set; } = null!;
    public string Tipo { get; set; } = null!; // BI, Passaporte, Banco, etc
}

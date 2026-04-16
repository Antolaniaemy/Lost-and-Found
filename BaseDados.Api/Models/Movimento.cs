namespace BaseDados.Api.Models;

public class Movimento
{
    public int Id { get; set; }

    public DateTime Data { get; set; } = DateTime.UtcNow;

    public string Descricao { get; set; } = null!;

    public decimal Valor { get; set; }
public DateTime DataAtivacao { get; set; }
    public int CartaoVirtualId { get; set; }
    public CartaoVirtual CartaoVirtual { get; set; } = null!;
}



namespace BaseDados.Api.Models;

public class CartaoVirtual
{
    public int Id { get; set; }

    // Nome do cartão (ex: BI, Passaporte, Banco BAI)
    public string Nome { get; set; } = null!;

    // Tipo do cartão (BI, Passaporte, Banco, CartaConducao, etc)
    public string Tipo { get; set; } = null!;

    // Indica se está ativo
    public bool Ativo { get; set; }

    // Quando foi ativado (para calcular 1h30)
    public DateTime? DataAtivacao { get; set; }

    // 🔗 Relação com cartão físico
    public int CartaoFisicoId { get; set; }
    public CartaoFisico CartaoFisico { get; set; } = null!;
    public bool Bloqueado { get; set; }
   public string Token { get; set; } = null!;
    // 🔗 Movimentos
    public ICollection<Movimento> Movimentos { get; set; } = new List<Movimento>();
}

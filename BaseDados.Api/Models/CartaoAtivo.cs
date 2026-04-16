namespace BaseDados.Api.Models;
public class CartaoAtivo
{
    public int Id { get; set; }
    public int CartaoVirtualId { get; set; }
    public DateTime DataAtivacao { get; set; }
    public CartaoVirtual? CartaoVirtual { get; set; }
}

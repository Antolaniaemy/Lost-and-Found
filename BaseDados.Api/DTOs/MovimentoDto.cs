public class MovimentoDto
{
    public int Id { get; set; }
    public string Cartao { get; set; } = null!;
    public string Tipo { get; set; } = null!;
    public DateTime Data { get; set; }
    public string Descricao { get; set; } = null!;
}

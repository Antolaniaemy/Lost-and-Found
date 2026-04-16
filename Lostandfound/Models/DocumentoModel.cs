namespace Lostandfound.Models
{
    public class DocumentoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public long Tamanho { get; set; }
        public DateTime DataUpload { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool Publico { get; set; } = true;
    }
}
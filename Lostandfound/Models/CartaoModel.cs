using System;

namespace Lostandfound.Models
{
    public class CartaoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; }

        // Novas propriedades para o cartão físico NTAG
        public string? NtagUid { get; set; }
        public string? LinkPerfil { get; set; }
        public DateTime? GravadoEm { get; set; }
    }
}
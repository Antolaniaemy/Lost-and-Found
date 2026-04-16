using System;

namespace Lostandfound.Models
{
    public class EventoConexaoModel
    {
        private string _tipoEvento = string.Empty;

        public int Id { get; set; }
        public string DispositivoNome { get; set; } = string.Empty;
        public string DispositivoMac { get; set; } = string.Empty;
        public DateTime Data { get; set; }

        public string TipoEvento
        {
            get => _tipoEvento;
            set => _tipoEvento = value ?? string.Empty;
        }

        public int Rssi { get; set; }
        public string Descricao { get; set; } = string.Empty;

        public string CorEvento
        {
            get
            {
                return TipoEvento?.ToUpperInvariant() switch
                {
                    "CONECTADO" => "#4CAF50",      // Verde
                    "RECONECTADO" => "#2196F3",     // Azul
                    "ALERTA" => "#FF9800",          // Laranja
                    "DESCONECTADO" => "#F44336",    // Vermelho
                    "INFO" => "#9E9E9E",            // Cinza
                    _ => "#9E9E9E"                   // Cinza padrão
                };
            }
        }
    }
}
namespace BaseDados.Api.DTOs
{
   public class DispositivoBLEResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string MacAddress { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool Conectado { get; set; }
    public DateTime? UltimaVezVisto { get; set; }  // Manter anulável
    public DateTime CriadoEm { get; set; }
    // No DTO DispositivoPareadoModel da API
    public string Tipo { get; set; } = "Desconhecido";
    
}

    public class BindBleRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string? DeviceType { get; set; }
    }

    public class VerificarDispositivoRequest
    {
        public string MacAddress { get; set; } = string.Empty;
    }

    public class UpdateDispositivoStatusRequest
    {
        public bool Ativo { get; set; }
    }

    public class CreateEventoBLEDto
    {
        public string Tipo { get; set; } = string.Empty; // CONECTADO, DESCONECTADO, ALERTA, RECONECTADO, BIND
        public int? DispositivoBLEId { get; set; }
        public int? Rssi { get; set; }
        public string? Descricao { get; set; }
    }

    public class EventoBLEResponseDto
    {
        public int Id { get; set; }
        public string DispositivoNome { get; set; } = string.Empty;
        public string DispositivoMac { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public string TipoEvento { get; set; } = string.Empty;
        public int Rssi { get; set; }
        public string? Descricao { get; set; }
        public string CorEvento
        {
            get
            {
                return TipoEvento switch
                {
                    "CONECTADO" => "#4CAF50",
                    "RECONECTADO" => "#2196F3",
                    "ALERTA" => "#FF9800",
                    "DESCONECTADO" => "#F44336",
                    "BIND" => "#9C27B0",
                    "ATIVADO" => "#4CAF50",
                    "DESATIVADO" => "#9E9E9E",
                    _ => "#9E9E9E"
                };
            }
        }
    }
}
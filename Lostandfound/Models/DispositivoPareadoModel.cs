using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lostandfound.Models
{
    public class DispositivoPareadoModel : INotifyPropertyChanged
    {
        private int _id;
        private string _nome = string.Empty;
        private string _macAddress = string.Empty;
        private string _deviceType = string.Empty;
        private string _tipo = string.Empty;
        private bool _ativo;
        private bool _conectado;
        private DateTime? _ultimaVezVisto;
        private int _rssi;
        private DateTime? _dataConexao;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Nome { get => _nome; set { _nome = value; OnPropertyChanged(); } }
        public string MacAddress { get => _macAddress; set { _macAddress = value?.ToUpperInvariant() ?? ""; OnPropertyChanged(); } }
        public string DeviceType { get => _deviceType; set { _deviceType = value; OnPropertyChanged(); } }

        public string Tipo
        {
            get => _tipo;
            set { _tipo = value; OnPropertyChanged(); }
        }

        public bool Ativo { get => _ativo; set { _ativo = value; OnPropertyChanged(); OnPropertyChanged(nameof(CorEstado)); } }

        public bool Conectado
        {
            get => _conectado;
            set
            {
                if (_conectado != value)
                {
                    _conectado = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Estado));
                    OnPropertyChanged(nameof(CorEstado));
                    OnPropertyChanged(nameof(TempoConexao));
                }
            }
        }

        public DateTime? UltimaVezVisto { get => _ultimaVezVisto; set { _ultimaVezVisto = value; OnPropertyChanged(); OnPropertyChanged(nameof(TempoConexao)); } }
        public int Rssi { get => _rssi; set { _rssi = value; OnPropertyChanged(); } }
        public DateTime? DataConexao { get => _dataConexao; set { _dataConexao = value; OnPropertyChanged(); OnPropertyChanged(nameof(TempoConexao)); } }

        public string Estado => Conectado ? "Conectado" : "Desconectado";
        public string CorEstado => Conectado ? "#4CAF50" : "#F44336";

        public string TempoConexao
        {
            get
            {
                if (Conectado && DataConexao.HasValue)
                {
                    var tempo = DateTime.Now - DataConexao.Value;
                    if (tempo.TotalSeconds < 60) return $"Conectado há {tempo.Seconds}s";
                    if (tempo.TotalMinutes < 60) return $"Conectado há {tempo.Minutes}min";
                    return $"Conectado há {tempo.Hours}h";
                }
                if (UltimaVezVisto.HasValue)
                    return $"Visto às {UltimaVezVisto.Value:HH:mm}";
                return "Nunca conectado";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lostandfound.Models
{
    public class DispositivoLocalizarModel : INotifyPropertyChanged
    {
        private string _nome = string.Empty;
        private string _macAddress = string.Empty;
        private int _rssi;
        private bool _conectado;

        public string Nome
        {
            get => _nome;
            set { _nome = value; OnPropertyChanged(); }
        }

        public string MacAddress
        {
            get => _macAddress;
            set { _macAddress = value; OnPropertyChanged(); }
        }

        public int Rssi
        {
            get => _rssi;
            set
            {
                if (_rssi != value)
                {
                    _rssi = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Cor));
                }
            }
        }

        public bool Conectado
        {
            get => _conectado;
            set { _conectado = value; OnPropertyChanged(); OnPropertyChanged(nameof(EstadoTexto)); }
        }

        public string EstadoTexto => Conectado ? "Conectado" : "Desconectado";

        public string Cor => Rssi switch
        {
            > -50 => "#4CAF50",
            > -65 => "#8BC34A",
            > -75 => "#FFC107",
            > -85 => "#FF9800",
            _ => "#F44336"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
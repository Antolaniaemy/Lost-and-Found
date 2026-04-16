using Plugin.BLE.Abstractions.Contracts;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lostandfound.Models
{
    public class DispositivoBleModel : INotifyPropertyChanged
    {
        private string _estado = "";
        private int _rssi;
        private string _tipo = "Desconhecido";

        public Guid DeviceGuid { get; set; }

        public string Nome { get; set; } = "";

        public string MacAddress { get; set; } = "";

        public IDevice? Device { get; set; }

        public string Tipo
        {
            get => _tipo;
            set
            {
                _tipo = value;
                OnPropertyChanged();
            }
        }

        public string Estado
        {
            get => _estado;
            set
            {
                _estado = value;
                OnPropertyChanged();
            }
        }

        public int Rssi
        {
            get => _rssi;
            set
            {
                _rssi = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
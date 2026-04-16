using System.Collections.ObjectModel;
using Lostandfound.Models;

namespace Lostandfound.Services
{
    public class DispositivoStateService
    {
        private readonly Dictionary<string, bool> _conectados = new();
        private readonly Dictionary<string, int> _rssiValues = new();

        public event EventHandler<DispositivoBleModel>? EstadoChanged;

        public void AtualizarEstado(DispositivoBleModel dispositivo)
        {
            var mac = dispositivo.MacAddress;
            _conectados[mac] = dispositivo.Estado == "Conectado";
            _rssiValues[mac] = dispositivo.Rssi;

            EstadoChanged?.Invoke(this, dispositivo);
        }

        public bool EstaConectado(string macAddress)
        {
            return _conectados.TryGetValue(macAddress, out var conectado) && conectado;
        }

        public int GetRssi(string macAddress)
        {
            return _rssiValues.TryGetValue(macAddress, out var rssi) ? rssi : 0;
        }
    }
}
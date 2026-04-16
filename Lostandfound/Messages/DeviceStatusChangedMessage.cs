using Lostandfound.Models;

namespace Lostandfound.Messages
{
    public class DeviceStatusChangedMessage
    {
        public DispositivoBleModel Device { get; }

        public DeviceStatusChangedMessage(DispositivoBleModel device)
        {
            Device = device;
        }
    }
}
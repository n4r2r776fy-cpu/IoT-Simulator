using System.Collections.Generic;

namespace SmartHome.Domain
{
    public interface IDeviceManager
    {
        void AddDevice(IDevice device);
        void RemoveDeviceById(string id);
        IDevice GetDeviceById(string id);
        IReadOnlyList<IDevice> GetAllDevices();
        IEnumerable<System.Linq.IGrouping<string, IDevice>> GetDevicesGroupedByType();
        System.Collections.Generic.List<IDevice> GetActiveDevices();
    }
}

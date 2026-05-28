using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHome.Domain
{
    public class DeviceManager : IDeviceManager
    {
        private readonly List<IDevice> _devices = new();
        private readonly Dictionary<string, IDevice> _deviceMap = new(StringComparer.OrdinalIgnoreCase);

        public void AddDevice(IDevice device)
        {
            if (device == null) throw new ArgumentNullException(nameof(device));
            if (!_deviceMap.ContainsKey(device.Id))
            {
                _devices.Add(device);
                _deviceMap[device.Id] = device;
            }
        }

        public void RemoveDeviceById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id", nameof(id));
            if (!_deviceMap.TryGetValue(id, out var device))
                throw new DeviceNotFoundException(id);
            _deviceMap.Remove(id);
            _devices.Remove(device);
        }

        public IDevice GetDeviceById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id", nameof(id));
            if (!_deviceMap.TryGetValue(id, out var device))
                throw new DeviceNotFoundException(id);
            return device;
        }

        public IReadOnlyList<IDevice> GetAllDevices() => _devices.AsReadOnly();

        // Complex LINQ: Group devices by their concrete type name
        public IEnumerable<IGrouping<string, IDevice>> GetDevicesGroupedByType()
        {
            return _devices
                .GroupBy(d => d.GetType().Name)
                .OrderBy(g => g.Key);
        }

        // Complex LINQ: filter active devices using method syntax
        public List<IDevice> GetActiveDevices()
        {
            return _devices
                .Where(d => d != null && d.IsOn)
                .OrderBy(d => d.Id)
                .ToList();
        }
    }
}

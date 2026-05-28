using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using SmartHome.Domain;

namespace SmartHome.App
{
    public static class StateSerializer
    {
        public static SmartHomeStateDTO ToDto(IDeviceManager deviceManager, IRepository<ISensor> sensorRepo, IRepository<IController> controllerRepo)
        {
            var dto = new SmartHomeStateDTO();
            foreach (var d in deviceManager.GetAllDevices())
            {
                try
                {
                    dto.Devices.Add(new DeviceDTO { Id = d.Id, IsOn = d.IsOn, Type = d.GetType().Name });
                }
                catch { }
            }
            foreach (var s in sensorRepo.GetAll())
            {
                try
                {
                    double? val = null;
                    try { val = s.ReadValue(); } catch { }
                    dto.Sensors.Add(new SensorDTO { Id = s.Id, Type = s.GetType().Name, LastValue = val });
                }
                catch { }
            }
            foreach (var c in controllerRepo.GetAll())
            {
                try
                {
                    var ct = new ControllerDTO { Type = c.GetType().Name };
                    try { ct.SensorIds.AddRange(c.GetRegisteredSensorIds()); } catch { }
                    try { ct.DeviceIds.AddRange(c.GetRegisteredDeviceIds()); } catch { }
                    dto.Controllers.Add(ct);
                }
                catch { }
            }
            return dto;
        }

        public static void SaveToFile(SmartHomeStateDTO state, string path)
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(state, opts);
            File.WriteAllText(path, json);
        }

        public static SmartHomeStateDTO LoadFromFile(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<SmartHomeStateDTO>(json) ?? new SmartHomeStateDTO();
        }
    }
}

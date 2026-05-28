using System.Collections.Generic;

namespace SmartHome.App
{
    public class SmartHomeStateDTO
    {
        public List<DeviceDTO> Devices { get; set; } = new();
        public List<SensorDTO> Sensors { get; set; } = new();
        public List<ControllerDTO> Controllers { get; set; } = new();
    }

    public class DeviceDTO
    {
        public string Id { get; set; } = string.Empty;
        public bool IsOn { get; set; }
        public string Type { get; set; } = string.Empty;
    }

    public class SensorDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public double? LastValue { get; set; }
    }

    public class ControllerDTO
    {
        public string Type { get; set; } = string.Empty;
        public List<string> SensorIds { get; set; } = new();
        public List<string> DeviceIds { get; set; } = new();
    }
}

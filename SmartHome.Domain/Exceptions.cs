using System;

namespace SmartHome.Domain
{
    public class DeviceNotFoundException : Exception
    {
        public DeviceNotFoundException(string id) : base($"Device with id '{id}' not found.") { }
    }

    public class SensorCalibrationException : Exception
    {
        public SensorCalibrationException(string message, Exception? inner = null) : base(message, inner) { }
    }
}

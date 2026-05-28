namespace SmartHome.Domain
{
    public interface IController
    {
        void RegisterSensor(ISensor sensor);
        void UnregisterSensor(ISensor sensor);
        void RegisterDevice(IDevice device);
        void Update();
        System.Collections.Generic.IReadOnlyList<string> GetRegisteredSensorIds();
        System.Collections.Generic.IReadOnlyList<string> GetRegisteredDeviceIds();
    }
}

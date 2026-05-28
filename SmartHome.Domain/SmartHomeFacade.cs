using System;
using System.Linq;
using System.Collections.Generic;

namespace SmartHome.Domain
{
    public class SmartHomeFacade : IDisposable
    {
        private readonly IDeviceManager _deviceManager;
        private readonly IRepository<ISensor> _sensorRepo;
        private readonly IRepository<IController> _controllerRepo;
        private readonly List<(ISensor sensor, EventHandler<SensorValueChangedEventArgs> handler)> _subscriptions = new();

        public event EventHandler<SensorValueChangedEventArgs>? SensorValueChanged;

        public SmartHomeFacade(IDeviceManager deviceManager, IRepository<ISensor> sensorRepo, IRepository<IController> controllerRepo)
        {
            _deviceManager = deviceManager ?? throw new ArgumentNullException(nameof(deviceManager));
            _sensorRepo = sensorRepo ?? throw new ArgumentNullException(nameof(sensorRepo));
            _controllerRepo = controllerRepo ?? throw new ArgumentNullException(nameof(controllerRepo));
        }

        public void RegisterDevice(IDevice device)
        {
            _deviceManager.AddDevice(device);
        }

        public void RegisterSensor(ISensor sensor)
        {
            _sensorRepo.Add(sensor);
            EventHandler<SensorValueChangedEventArgs> handler = (_, args) => SensorValueChanged?.Invoke(this, args);
            sensor.ValueChanged += handler;
            _subscriptions.Add((sensor, handler));
        }

        public void RegisterController(IController controller)
        {
            _controllerRepo.Add(controller);
        }

        public void AttachSensorToController(string sensorId, IController controller)
        {
            var sensor = _sensorRepo.GetAll().FirstOrDefault(s => string.Equals(s.Id, sensorId, StringComparison.OrdinalIgnoreCase));
            if (sensor == null) throw new ArgumentException("Sensor not found", nameof(sensorId));
            controller.RegisterSensor(sensor);
        }

        public void TurnOnDevice(string deviceId)
        {
            var d = _deviceManager.GetDeviceById(deviceId);
            d.TurnOn();
        }

        public void TurnOffDevice(string deviceId)
        {
            var d = _deviceManager.GetDeviceById(deviceId);
            d.TurnOff();
        }

        public double ReadSensorValue(string sensorId)
        {
            var sensor = _sensorRepo.GetAll().FirstOrDefault(s => string.Equals(s.Id, sensorId, StringComparison.OrdinalIgnoreCase));
            if (sensor == null) throw new ArgumentException("Sensor not found", nameof(sensorId));
            return sensor.ReadValue();
        }

        public IReadOnlyList<IDevice> GetAllDevices() => _deviceManager.GetAllDevices();

        public IEnumerable<ISensor> GetAllSensors() => _sensorRepo.GetAll();

        public void Dispose()
        {
            foreach (var (sensor, handler) in _subscriptions)
            {
                try { sensor.ValueChanged -= handler; } catch { }
            }
            _subscriptions.Clear();
        }
    }
}

using System.Collections.Generic;

namespace SmartHome.Domain
{
    public abstract class ControllerBase : IController, System.IDisposable
    {
        private readonly List<ISensor> _sensors = new();
        private readonly List<IDevice> _devices = new();
        private readonly List<System.EventHandler<SensorValueChangedEventArgs>> _handlers = new();
        public virtual void RegisterSensor(ISensor sensor)
        {
            if (sensor == null) throw new System.ArgumentNullException(nameof(sensor));
            _sensors.Add(sensor);
            System.EventHandler<SensorValueChangedEventArgs> handler = (s, e) => OnSensorValueChanged(s, e);
            _handlers.Add(handler);
            sensor.ValueChanged += handler;
        }
        public virtual void UnregisterSensor(ISensor sensor)
        {
            if (sensor == null) return;
            var idx = _sensors.IndexOf(sensor);
            if (idx >= 0)
            {
                _sensors.RemoveAt(idx);
                if (idx < _handlers.Count)
                {
                    var handler = _handlers[idx];
                    sensor.ValueChanged -= handler;
                    _handlers.RemoveAt(idx);
                }
            }
        }
        public virtual void RegisterDevice(IDevice device)
        {
            if (device == null) throw new System.ArgumentNullException(nameof(device));
            _devices.Add(device);
        }
        protected IReadOnlyList<ISensor> Sensors => _sensors.AsReadOnly();
        protected IReadOnlyList<IDevice> Devices => _devices.AsReadOnly();
        public abstract void Update();

        // Allow derived controllers to handle sensor events (for recursion guards, batching, etc.)
        protected virtual void OnSensorValueChanged(object sender, SensorValueChangedEventArgs e)
        {
            Update();
        }

        public System.Collections.Generic.IReadOnlyList<string> GetRegisteredSensorIds()
        {
            var ids = new System.Collections.Generic.List<string>();
            foreach (var s in _sensors)
            {
                try { ids.Add(s.Id); } catch { }
            }
            return ids.AsReadOnly();
        }

        public System.Collections.Generic.IReadOnlyList<string> GetRegisteredDeviceIds()
        {
            var ids = new System.Collections.Generic.List<string>();
            foreach (var d in _devices)
            {
                try { ids.Add(d.Id); } catch { }
            }
            return ids.AsReadOnly();
        }

        public void Dispose()
        {
            for (int i = 0; i < _sensors.Count; i++)
            {
                try
                {
                    var sensor = _sensors[i];
                    if (i < _handlers.Count)
                    {
                        sensor.ValueChanged -= _handlers[i];
                    }
                }
                catch { }
            }
            _sensors.Clear();
            _handlers.Clear();
            _devices.Clear();
        }
    }
}

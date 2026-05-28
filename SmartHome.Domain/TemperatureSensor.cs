using System;

namespace SmartHome.Domain
{
    public class TemperatureSensor : SensorBase
    {
        private readonly Random _rand = new();
        private readonly double _min;
        private readonly double _max;
        public TemperatureSensor(string id, double min = -40, double max = 125) : base(id)
        {
            if (min >= max) throw new ArgumentException("min має бути менше за max", nameof(min));
            _min = min;
            _max = max;
        }
        public override double ReadValue()
        {
            var val = _min + _rand.NextDouble() * (_max - _min);
            // Delegate significant-change detection to base class
            RaiseValueChanged(val);
            return val;
        }
        public override string Describe() => $"Температурний датчик {Id}";
    }
}

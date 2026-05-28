namespace SmartHome.Domain
{
    public abstract class SensorBase : ISensor
    {
        public event System.EventHandler<SensorValueChangedEventArgs> ValueChanged;

        private double? _lastValue;
        // Threshold for considering a value change significant. Subclasses may override by shadowing if needed.
        protected virtual double SignificantChangeThreshold => 0.0001;

        protected void RaiseValueChanged(double value)
        {
            if (!_lastValue.HasValue || System.Math.Abs(value - _lastValue.Value) > SignificantChangeThreshold)
            {
                _lastValue = value;
                ValueChanged?.Invoke(this, new SensorValueChangedEventArgs(Id, value));
            }
        }

        private readonly string _id;
        protected SensorBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new System.ArgumentException("Id не може бути порожнім", nameof(id));
            _id = id;
        }
        public string Id => _id;
        public abstract double ReadValue();
        public virtual string Describe() => $"Датчик {Id}";
    }
}

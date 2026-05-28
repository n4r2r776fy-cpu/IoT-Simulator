namespace SmartHome.Domain
{
    public abstract class DeviceBase : IDevice
    {
        private readonly string _id;
        private bool _isOn;
        protected DeviceBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new System.ArgumentException("Id не може бути порожнім", nameof(id));
            _id = id;
            _isOn = false;
        }
        public string Id => _id;
        public bool IsOn => _isOn;
        public virtual void TurnOn() => _isOn = true;
        public virtual void TurnOff() => _isOn = false;
        public virtual string Status() => IsOn ? "On" : "Off";
    }
}

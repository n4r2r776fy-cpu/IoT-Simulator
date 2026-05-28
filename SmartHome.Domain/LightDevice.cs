namespace SmartHome.Domain
{
    public class LightDevice : DeviceBase
    {
        public LightDevice(string id) : base(id) { }
        public override void TurnOn() { base.TurnOn(); }
        public override void TurnOff() { base.TurnOff(); }
        public override string Status() => IsOn ? "Увімкнено" : "Вимкнено";
    }
}

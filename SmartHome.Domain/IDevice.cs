namespace SmartHome.Domain
{
    public interface IDevice
    {
        string Id { get; }
        void TurnOn();
        void TurnOff();
        bool IsOn { get; }
    }
}

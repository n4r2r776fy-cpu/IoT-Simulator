namespace SmartHome.Domain
{
    public interface ISensor
    {
        string Id { get; }
        double ReadValue();
        event System.EventHandler<SensorValueChangedEventArgs> ValueChanged;
    }
}

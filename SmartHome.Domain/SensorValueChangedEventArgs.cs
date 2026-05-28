namespace SmartHome.Domain
{
    public class SensorValueChangedEventArgs : System.EventArgs
    {
        public string SensorId { get; }
        public double Value { get; }
        public SensorValueChangedEventArgs(string sensorId, double value)
        {
            SensorId = sensorId;
            Value = value;
        }
    }
}

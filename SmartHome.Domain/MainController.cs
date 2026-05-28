using System.Linq;

namespace SmartHome.Domain
{
    public class MainController : ControllerBase
    {
        private bool _isUpdating;

        protected override void OnSensorValueChanged(object sender, SensorValueChangedEventArgs e)
        {
            if (_isUpdating) return;
            try
            {
                _isUpdating = true;
                base.OnSensorValueChanged(sender, e);
            }
            finally
            {
                _isUpdating = false;
            }
        }
        public override void Update()
        {
            foreach (var sensor in Sensors)
            {
                if (sensor is TemperatureSensor temp)
                {
                    var t = temp.ReadValue();
                    if (t > 25)
                    {
                        foreach (var d in Devices.OfType<LightDevice>()) d.TurnOn();
                    }
                    else
                    {
                        foreach (var d in Devices.OfType<LightDevice>()) d.TurnOff();
                    }
                }
            }
        }
    }
}

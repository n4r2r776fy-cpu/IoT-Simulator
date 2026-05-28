using System;

namespace SmartHome.Domain
{
    public class EnergySaverDecorator : DeviceDecorator
    {
        private readonly Func<bool> _isEnergySavingActive;

        public EnergySaverDecorator(IDevice inner, Func<bool> isEnergySavingActive) : base(inner)
        {
            _isEnergySavingActive = isEnergySavingActive ?? (() => false);
        }

        public override void TurnOn()
        {
            if (_isEnergySavingActive())
            {
                // Energy saver active — do not turn on to save energy
                return;
            }
            base.TurnOn();
        }
    }
}

using System;
using System.Timers;

namespace SmartHome.Domain
{
    public class AutoOffTimerDecorator : DeviceDecorator
    {
        private readonly System.Timers.Timer _timer;
        private readonly double _intervalMs;

        public AutoOffTimerDecorator(IDevice inner, double intervalMilliseconds) : base(inner)
        {
            if (intervalMilliseconds <= 0) throw new ArgumentOutOfRangeException(nameof(intervalMilliseconds));
            _intervalMs = intervalMilliseconds;
            _timer = new System.Timers.Timer(_intervalMs) { AutoReset = false };
            _timer.Elapsed += OnElapsed;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            try
            {
                _timer.Stop();
                _timer.Interval = _intervalMs;
                _timer.Start();
            }
            catch { }
        }

        public override void TurnOff()
        {
            try { _timer.Stop(); } catch { }
            base.TurnOff();
        }

        private void OnElapsed(object? sender, ElapsedEventArgs e)
        {
            try { Inner.TurnOff(); } catch { }
        }

        public override void Dispose()
        {
            _timer.Elapsed -= OnElapsed;
            _timer.Dispose();
            base.Dispose();
        }
    }
}

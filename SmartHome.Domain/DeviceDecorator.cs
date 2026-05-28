using System;

namespace SmartHome.Domain
{
    public abstract class DeviceDecorator : IDevice, IDisposable
    {
        protected readonly IDevice Inner;
        protected DeviceDecorator(IDevice inner)
        {
            Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public virtual string Id => Inner.Id;
        public virtual bool IsOn => Inner.IsOn;
        public virtual void TurnOn() => Inner.TurnOn();
        public virtual void TurnOff() => Inner.TurnOff();

        public virtual void Dispose()
        {
            if (Inner is IDisposable d) d.Dispose();
        }
    }
}

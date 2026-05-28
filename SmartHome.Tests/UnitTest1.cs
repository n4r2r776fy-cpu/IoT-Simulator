using Xunit;
using SmartHome.Domain;

namespace SmartHome.Tests;

public class UnitTest1
{
    [Fact]
    public void TemperatureSensor_ReadsWithinRange()
    {
        var s = new TemperatureSensor("t1", 0, 100);
        var val = s.ReadValue();
        Assert.InRange(val, 0, 100);
    }

    [Fact]
    public void LightDevice_TurnOnOff()
    {
        var l = new LightDevice("l1");
        Assert.False(l.IsOn);
        l.TurnOn();
        Assert.True(l.IsOn);
        l.TurnOff();
        Assert.False(l.IsOn);
    }
}

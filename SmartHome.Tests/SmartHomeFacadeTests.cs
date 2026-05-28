using System;
using Xunit;
using Moq;
using SmartHome.Domain;
using System.Collections.Generic;

namespace SmartHome.Tests
{
    public class SmartHomeFacadeTests
    {
        [Fact]
        public void RegisterSensor_InvokesSensorRepositoryAndSubscribes()
        {
            var deviceManager = new DeviceManager();
            var sensorRepo = new Repository<ISensor>();
            var controllerRepo = new Repository<IController>();
            var facade = new SmartHomeFacade(deviceManager, sensorRepo, controllerRepo);

            var mockSensor = new Mock<ISensor>();
            mockSensor.SetupGet(s => s.Id).Returns("s1");
            bool eventRaised = false;
            mockSensor.Setup(s => s.ReadValue()).Returns(12.3);

            facade.SensorValueChanged += (_, __) => eventRaised = true;

            facade.RegisterSensor(mockSensor.Object);

            // simulate sensor value changed
            mockSensor.Raise(s => s.ValueChanged += null, EventArgs.Empty, new SensorValueChangedEventArgs("s1", 12.3));

            Assert.Contains(mockSensor.Object, sensorRepo.GetAll());
            Assert.True(eventRaised);
        }

        [Fact]
        public void TurnOnDevice_UsesDeviceManager()
        {
            var deviceManager = new DeviceManager();
            var sensorRepo = new Repository<ISensor>();
            var controllerRepo = new Repository<IController>();
            var facade = new SmartHomeFacade(deviceManager, sensorRepo, controllerRepo);

            var light = new LightDevice("l1");
            deviceManager.AddDevice(light);

            facade.TurnOnDevice("l1");
            Assert.True(light.IsOn);

            facade.TurnOffDevice("l1");
            Assert.False(light.IsOn);
        }
    }
}

using System;
using SmartHome.Domain;

namespace SmartHome.App
{
	class Program
	{
		static void Main(string[] args)
		{
			var deviceManager = new DeviceManager();
			var sensorRepo = new Repository<ISensor>();
			var controllerRepo = new Repository<IController>();

			var sensor = new TemperatureSensor("temp-1");
			var light = new LightDevice("light-1");
			var ctrl = new MainController();
			deviceManager.AddDevice(light);
			sensorRepo.Add(sensor);
			controllerRepo.Add(ctrl);
			ctrl.RegisterSensor(sensor);
			ctrl.RegisterDevice(light);
			ctrl.Update();
			Console.WriteLine($"Датчик {sensor.Id} => {sensor.ReadValue():F2}");
			Console.WriteLine($"Пристрій {light.Id} стан: {(light.IsOn ? "Увімкнено" : "Вимкнено")}");

			var state = StateSerializer.ToDto(deviceManager, sensorRepo, controllerRepo);
			var path = "smarthome_state.json";
			StateSerializer.SaveToFile(state, path);
			var loaded = StateSerializer.LoadFromFile(path);
			Console.WriteLine($"Saved {loaded.Devices.Count} devices, {loaded.Sensors.Count} sensors, {loaded.Controllers.Count} controllers");
		}
	}
}

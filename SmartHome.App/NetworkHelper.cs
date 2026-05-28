using System;
using System.Threading;
using SmartHome.Domain;

namespace SmartHome.App
{
    public static class NetworkHelper
    {
        public static double SimulateSensorRead(ISensor sensor)
        {
            if (sensor == null) throw new ArgumentNullException(nameof(sensor));

            const int maxRetries = 3;
            const int baseDelayMs = 200;
            int attempt = 0;

            while (true)
            {
                try
                {
                    return sensor.ReadValue();
                }
                catch (Exception ex)
                {
                    attempt++;
                    if (attempt > maxRetries)
                    {
                        throw new SensorCalibrationException($"Failed to read sensor {sensor.Id} after {maxRetries} retries.", ex);
                    }

                    var delay = (int)(Math.Pow(2, attempt - 1) * baseDelayMs);
                    Thread.Sleep(delay);
                }
            }
        }
    }
}

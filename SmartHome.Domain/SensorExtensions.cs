using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHome.Domain
{
    public static class SensorExtensions
    {
        public static int GetActiveSensorsCount(this IEnumerable<ISensor> sensors, Func<ISensor, bool>? isActive = null)
        {
            if (sensors == null) throw new ArgumentNullException(nameof(sensors));
            isActive ??= (s) =>
            {
                try
                {
                    var v = s.ReadValue();
                    return !double.IsNaN(v) && !double.IsInfinity(v);
                }
                catch
                {
                    return false;
                }
            };

            return sensors.Where(s => isActive(s)).Count();
        }
    }
}

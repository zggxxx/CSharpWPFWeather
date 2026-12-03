using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_Weather.Models.VO
{
    public class WeatherVO
    {
        public string Time { get; set; }
        public double TemperatureMax { get; set; }
        public double TemperatureMin { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_Weather.Models
{
    public class Weather
    {
        public List<long> time {  get; set; }
        public List<double> temperature_2m_max {  get; set; }
        public List<double> temperature_2m_min { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureConverter
{
    internal class TemperatureConversion
    {
        private double _c;
        private double _f;

        public double C { get; set; }
        public double F { get; set; }

        /* 攝氏轉華氏 */
        public double ToFahrenheit(double celsius)
        {            
            return (9.0 / 5.0) * celsius + 32.0;            
        }       

        /* 華氏轉攝氏 */
        public double ToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32.0) * (5.0 / 9.0);
        }
    }
}

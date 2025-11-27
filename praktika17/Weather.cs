using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
    struct Weather
    {
        public string City;
        public double? Temperature;
        public Weather(string city, double? temperature)
        {
            City = city;
            Temperature = temperature;
        }
        public override string ToString()
        {
            if(Temperature == null)
            {
                return $"{City}, нет данных";
            }
            else
            {
                return $"{City}, {Temperature} градусов.";
            }
        }
    }
}

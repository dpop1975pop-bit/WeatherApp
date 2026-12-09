using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.src.model
{
        public class Source
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string ApiUrl { get; set; }
            public int? IdUnit { get; set; } // int? значит, что значение может быть пустым (null)
        }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace WeatherApp.src.model
{
    public class Unit
    {
        public int Id { get; set; }
        public string Parameter { get; set; }
        public string UnitName { get; set; }
        public double Coefficient { get; set; }

        // Сеттер, принимающий объект класса Unit (как просил наставник)
        private Unit _unit;

        public Unit NestedUnit
        {
            get { return _unit; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Единица измерения не может быть пустой!");
                _unit = value;
            }
        }
    }
}
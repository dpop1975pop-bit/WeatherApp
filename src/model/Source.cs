using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WeatherApp.src.model
{
    public class Source
    {
        // 1. Приватные поля (скрытая часть)
        private string _apiUrl;

        // 2. Свойство для Id (пока без проверок, просто get/set)
        public int Id { get; set; }

        // 3. Свойство для Name
        public string Name { get; set; }

        // 4. Свойство для IdUnit
        public int? IdUnit { get; set; }

        // 5. Свойство для ApiUrl с ПРОВЕРКОЙ 
        public string ApiUrl
        {
            get { return _apiUrl; }
            set
            {
                // Проверка на валидность адреса
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("URL не может быть пустым!");
                }
                if (!Uri.IsWellFormedUriString(value, UriKind.Absolute))
                {
                    throw new ArgumentException("Неверный формат URL! Укажите полный адрес (например, https://api...).");
                }

                _apiUrl = value;
            }
        }
    }
}

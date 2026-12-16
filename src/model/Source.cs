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

        // 2. Свойство для Id 
        public int Id { get; set; }

        // 3. Свойство для Name
        public string Name { get; set; } //экранировать 

        // 4. Свойство для IdUnit
        // 4. Свойство для IdUnit с проверкой (сеттер)
        private int? _idUnit;
        public int? IdUnit
        {
            get { return _idUnit; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Единица измерения (IdUnit) не может быть пустой!");
                _idUnit = value;
            }
        } 

        // 5. Свойство для ApiUrl с ПРОВЕРКОЙ 
        public string ApiUrl // сделать так что бы этот метод можно было использоввать перед созданием новой записи, после обновновления, на поле формы, 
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

using System;
using System.Data;
using WeatherApp.model;
using WeatherApp.test;

namespace WeatherApp.controller
{
    public class WeatherController
    {
        private WeatherRepository repo = new WeatherRepository();

        public DataTable UpdateAllCitiesWeather()
        {
            var cities = repo.GetAllCities();
            var generator = new TestDataGenerator(); // Создаем наш генератор

            foreach (var city in cities)
            {
                // Генерируем данные через класс из папки test
                WeatherRecord record = generator.GenerateRandomWeather(city.Id);

                // Передаем в репозиторий
                repo.AddWeatherRecord(record);
            }

            // Возвращаем результат
            return repo.GetAllActualWeather();
        }
    }
}

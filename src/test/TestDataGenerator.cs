using System;
using WeatherApp.model;

namespace WeatherApp.test
{
    public class TestDataGenerator
    {
        public WeatherRecord GenerateRandomWeather(int cityId)
        {
            Random rnd = new Random();
            return new WeatherRecord
            {
                CityId = cityId,
                Temperature = Math.Round(rnd.NextDouble() * 30 - 5, 1),
                WindSpeed = Math.Round(rnd.NextDouble() * 10, 1),
                WindDirection = rnd.Next(0, 360),
                Humidity = rnd.Next(40, 95),
                Pressure = rnd.Next(730, 770),
                Cloudiness = rnd.Next(0, 100),
                Precipitation = Math.Round(rnd.NextDouble() * 5, 1),
                Visibility = Math.Round(rnd.NextDouble() * 10 + 2, 1)
            };
        }
    }
}

using System;
using ObserverWeatherDemo.Interfaces;

namespace ObserverWeatherDemo.Observers
{
    public class WeatherDisplay : IObserver
    {
        public string Name { get; }

        public WeatherDisplay(string name) => Name = name;

        public void Update(float temperature)
        {
            Console.WriteLine($"{Name} показывает новую температуру: {temperature:0.##}°C");
        }
    }
}

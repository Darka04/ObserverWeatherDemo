using System;
using System.Collections.Generic;
using System.Linq;
using ObserverWeatherDemo.Interfaces;

namespace ObserverWeatherDemo.Subject
{
    public class WeatherStation : ISubject
    {
        private readonly List<IObserver> _observers = new();
        private float _temperature;

        public void RegisterObserver(IObserver observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            if (_observers.Contains(observer))
            {
                Console.WriteLine($"[WARN] Наблюдатель '{observer.Name}' уже подписан.");
                return;
            }
            _observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            if (observer == null)
            {
                Console.WriteLine("[WARN] Попытка удалить null-наблюдателя проигнорирована.");
                return;
            }
            if (!_observers.Remove(observer))
            {
                Console.WriteLine($"[WARN] Наблюдатель '{observer.Name}' не найден среди подписчиков.");
            }
        }

        public void NotifyObservers()
        {
            foreach (var obs in _observers.ToList())
            {
                try
                {
                    obs.Update(_temperature);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Ошибка уведомления '{obs.Name}': {ex.Message}");
                }
            }
        }

        public void SetTemperature(float newTemperature)
        {
            if (float.IsNaN(newTemperature) || float.IsInfinity(newTemperature))
                throw new ArgumentOutOfRangeException(nameof(newTemperature), "Некорректное значение температуры.");

            Console.WriteLine($"Изменение температуры: {newTemperature:0.##}°C");
            _temperature = newTemperature;
            NotifyObservers();
        }
    }
}

using System;
using ObserverWeatherDemo.Interfaces;

namespace ObserverWeatherDemo.Observers
{
    /// <summary>
    /// Имитация email-уведомления (для примера выводит в консоль).
    /// В реальном приложении здесь была бы интеграция с почтовым сервисом.
    /// </summary>
    public class EmailAlertObserver : IObserver
    {
        public string Name { get; }
        private readonly string _email;

        public EmailAlertObserver(string email)
        {
            _email = email ?? throw new ArgumentNullException(nameof(email));
            Name = $"EmailAlert({_email})";
        }

        public void Update(float temperature)
        {
            Console.WriteLine($"Отправлен email на {_email}: текущая температура {temperature:0.##}°C");
        }
    }
}

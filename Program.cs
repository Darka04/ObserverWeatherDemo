using System;
using ObserverWeatherDemo.Interfaces;
using ObserverWeatherDemo.Observers;
using ObserverWeatherDemo.Subject;

namespace ObserverWeatherDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            var weatherStation = new WeatherStation();

            IObserver mobileApp = new WeatherDisplay("Мобильное приложение");
            IObserver digitalBillboard = new WeatherDisplay("Электронное табло");
            IObserver emailAlert = new EmailAlertObserver("alerts@example.com");

            weatherStation.RegisterObserver(mobileApp);
            weatherStation.RegisterObserver(digitalBillboard);
            weatherStation.RegisterObserver(emailAlert);

            weatherStation.SetTemperature(25.0f);
            weatherStation.SetTemperature(30.0f);

            weatherStation.RemoveObserver(digitalBillboard);
            weatherStation.SetTemperature(28.0f);

            weatherStation.RemoveObserver(digitalBillboard);

            try
            {
                weatherStation.SetTemperature(float.NaN);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Некорректная температура: {ex.Message}");
            }
        }
    }
}

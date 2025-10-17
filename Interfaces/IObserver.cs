namespace ObserverWeatherDemo.Interfaces
{
    public interface IObserver
    {
        void Update(float temperature);
        string Name { get; }
    }
}

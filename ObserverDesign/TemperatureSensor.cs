namespace TemperatureObserver;

public class TemperatureSensor : ISubject
{
    private readonly List<IObserver> _observers = new();
    private double _temperature;

    // ── Subscription management ───────────────────────────────────────────────
    public void AddObserver(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($"[Sensor] {observer.GetType().Name} registered.\n");
    }

    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"[Sensor] {observer.GetType().Name} removed.\n");
    }

    // ── Push new temperature → auto-notify all observers ─────────────────────
    public void SetTemperature(double temperature)
    {
        _temperature = temperature;
        Console.WriteLine($"[Sensor] Temperature changed → {_temperature}°C");
        NotifyObservers();
        Console.WriteLine();
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers)
            observer.Update(_temperature);
    }
}
namespace TemperatureObserver;

// Observer: anyone who wants to be notified
public interface IObserver
{
    void Update(double temperature);
}

// Subject: the object being watched
public interface ISubject
{
    void AddObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void NotifyObservers();
}
namespace TemperatureObserver;

// ── 1. Phone Alert ────────────────────────────────────────────────────────────
public class PhoneAlert : IObserver
{
    public void Update(double temperature)
    {
        string status = temperature > 35 ? "⚠️  HIGH TEMP ALERT!" : "✅ Normal";
        Console.WriteLine($"  [PhoneAlert]  {temperature}°C — {status}");
    }
}

// ── 2. Dashboard Display ──────────────────────────────────────────────────────
public class Dashboard : IObserver
{
    public void Update(double temperature)
    {
        Console.WriteLine($"  [Dashboard]   Displaying temperature: {temperature}°C");
    }
}

// ── 3. Data Logger ────────────────────────────────────────────────────────────
public class DataLogger : IObserver
{
    private readonly List<double> _log = new();

    public void Update(double temperature)
    {
        _log.Add(temperature);
        Console.WriteLine($"  [DataLogger]  Logged {temperature}°C  (total entries: {_log.Count})");
    }
}
using TemperatureObserver;

var sensor    = new TemperatureSensor();

var phone     = new PhoneAlert();
var dashboard = new Dashboard();
var logger    = new DataLogger();

// ── Register observers ────────────────────────────────────────────────────────
sensor.AddObserver(phone);
sensor.AddObserver(dashboard);
sensor.AddObserver(logger);

// ── Simulate temperature readings ─────────────────────────────────────────────
sensor.SetTemperature(22.5);
sensor.SetTemperature(36.0);   // triggers phone alert

// ── Remove one observer, keep the others ─────────────────────────────────────
sensor.RemoveObserver(phone);

sensor.SetTemperature(18.0);   // PhoneAlert no longer notified
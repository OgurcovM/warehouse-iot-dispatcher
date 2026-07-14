using WarehouseIoT.Core;
using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Monitoring;

public sealed class MonitoringFeature : IMenuFeature
{
    public int Order => 20;

    public string Title => "Мониторинг IoT-датчиков";

    public string Description => "Температура, влажность, заряд батареи и состояние связи по складским зонам.";

    public void Execute(WarehouseContext context)
    {
        var service = new TelemetryService(context.State);
        while (true)
        {
            ConsoleUi.Header("Мониторинг IoT-датчиков");
            Console.WriteLine("1 — панель текущей телеметрии");
            Console.WriteLine("2 — имитировать цикл получения данных");
            Console.WriteLine("3 — принять показания вручную");
            Console.WriteLine("4 — показать отклонения");
            Console.WriteLine("0 — вернуться в главное меню");
            Console.Write("\nВыберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PrintDevices(service.GetDevices());
                    break;
                case "2":
                    service.SimulateCycle(Environment.TickCount);
                    ConsoleUi.Success("Цикл телеметрии обработан.");
                    ConsoleUi.WaitForKey();
                    break;
                case "3":
                    AcceptTelemetry(service);
                    break;
                case "4":
                    PrintAlerts(service.GetAlerts());
                    break;
                case "0":
                    return;
                default:
                    ConsoleUi.Error("Неизвестная команда.");
                    ConsoleUi.WaitForKey();
                    break;
            }
        }
    }

    private static void AcceptTelemetry(TelemetryService service)
    {
        var id = ConsoleUi.ReadRequired("Идентификатор устройства: ");
        var temperature = ConsoleUi.ReadDouble("Температура, °C: ", -50, 100);
        var humidity = ConsoleUi.ReadDouble("Влажность, %: ", 0, 100);
        var battery = ConsoleUi.ReadInt("Заряд, %: ", 0);
        if (battery > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(battery), "Заряд не может превышать 100 %.");
        }

        service.AcceptTelemetry(id, temperature, humidity, battery);
        ConsoleUi.Success("Телеметрия принята.");
        ConsoleUi.WaitForKey();
    }

    private static void PrintDevices(IEnumerable<IoTDevice> devices)
    {
        Console.WriteLine("\nДАТЧИК     ЗОНА         СОСТОЯНИЕ   T, °C   RH, %   БАТ., %   ПОСЛЕДНИЙ СЕАНС");
        Console.WriteLine(new string('─', 86));
        foreach (var device in devices)
        {
            Console.WriteLine(
                $"{device.Id,-11}{device.Zone,-13}{(device.IsOnline ? "в сети" : "нет связи"),-12}" +
                $"{device.TemperatureCelsius,6:F1}{device.HumidityPercent,8:F1}{device.BatteryPercent,9}   " +
                $"{device.LastSeen:dd.MM.yyyy HH:mm}");
        }

        ConsoleUi.WaitForKey();
    }

    private static void PrintAlerts(IEnumerable<DeviceAlert> alerts)
    {
        var rows = alerts.ToArray();
        Console.WriteLine("\nОТКЛОНЕНИЯ");
        Console.WriteLine(new string('─', 70));
        foreach (var alert in rows)
        {
            Console.ForegroundColor = alert.Severity == AlertSeverity.Critical
                ? ConsoleColor.Red
                : ConsoleColor.Yellow;
            Console.WriteLine($"[{alert.Severity}] {alert.Device.Id} / {alert.Device.Zone}: {alert.Message}");
        }

        Console.ResetColor();
        if (rows.Length == 0)
        {
            ConsoleUi.Success("Отклонений не обнаружено.");
        }

        ConsoleUi.WaitForKey();
    }
}


using WarehouseIoT.Domain;

namespace WarehouseIoT.Infrastructure;

public static class SeedData
{
    public static WarehouseState Create()
    {
        var now = DateTimeOffset.Now;
        return new WarehouseState
        {
            Products =
            [
                new Product { Sku = "SKU-1001", Name = "Контроллер IoT", Quantity = 42, ReorderLevel = 10, Location = "A-01-01" },
                new Product { Sku = "SKU-1002", Name = "Датчик температуры", Quantity = 18, ReorderLevel = 12, Location = "A-01-02" },
                new Product { Sku = "SKU-2001", Name = "Промышленный шлюз", Quantity = 6, ReorderLevel = 5, Location = "B-02-01" },
                new Product { Sku = "SKU-3001", Name = "RFID-метка", Quantity = 850, ReorderLevel = 200, Location = "C-01-04" }
            ],
            Devices =
            [
                new IoTDevice { Id = "TH-A01", Zone = "Зона A", TemperatureCelsius = 21.4, HumidityPercent = 46.0, BatteryPercent = 88, LastSeen = now, IsOnline = true },
                new IoTDevice { Id = "TH-B02", Zone = "Зона B", TemperatureCelsius = 23.1, HumidityPercent = 51.5, BatteryPercent = 64, LastSeen = now, IsOnline = true },
                new IoTDevice { Id = "TH-C01", Zone = "Зона C", TemperatureCelsius = 20.6, HumidityPercent = 44.2, BatteryPercent = 37, LastSeen = now, IsOnline = true }
            ]
        };
    }
}


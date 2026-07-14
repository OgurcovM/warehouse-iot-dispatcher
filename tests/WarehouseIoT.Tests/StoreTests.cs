using WarehouseIoT.Infrastructure;
using WarehouseIoT.Tests.Testing;

namespace WarehouseIoT.Tests;

public sealed class StoreTests : ITestCase
{
    public string Name => "Хранилище создает и повторно загружает начальные данные";

    public void Run()
    {
        var directory = Path.Combine(Path.GetTempPath(), "warehouse-iot-tests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "state.json");
        try
        {
            var store = new WarehouseStore(path);
            var state = store.Load();
            TestAssert.True(state.Products.Count >= 3, "Не созданы начальные товарные позиции");

            state.Products[0].Quantity += 1;
            store.Save(state);
            var loaded = store.Load();
            TestAssert.Equal(state.Products[0].Quantity, loaded.Products[0].Quantity, "Изменение не сохранено");
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}

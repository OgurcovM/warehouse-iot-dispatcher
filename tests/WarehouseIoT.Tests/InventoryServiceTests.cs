using WarehouseIoT.Features.Inventory;
using WarehouseIoT.Infrastructure;
using WarehouseIoT.Tests.Testing;

namespace WarehouseIoT.Tests;

public sealed class InventoryServiceTests : ITestCase
{
    public string Name => "Складской учет изменяет остатки и адрес хранения с проверкой ограничений";

    public void Run()
    {
        var state = SeedData.Create();
        var service = new InventoryService(state);
        var product = state.Products[0];
        var initialQuantity = product.Quantity;

        service.Receive(product.Sku, 8);
        TestAssert.Equal(initialQuantity + 8, product.Quantity, "Приемка не увеличила остаток");

        service.Issue(product.Sku, 3);
        TestAssert.Equal(initialQuantity + 5, product.Quantity, "Отгрузка не уменьшила остаток");

        service.Move(product.Sku, "d-04-02");
        TestAssert.Equal("D-04-02", product.Location, "Адрес хранения не нормализован");

        TestAssert.Throws<InvalidOperationException>(
            () => service.Issue(product.Sku, product.Quantity + 1),
            "Разрешена отгрузка сверх остатка");
    }
}

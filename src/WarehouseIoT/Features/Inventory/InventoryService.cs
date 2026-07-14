using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Inventory;

public sealed class InventoryService(WarehouseState state)
{
    public IReadOnlyList<Product> GetAll() =>
        state.Products.OrderBy(product => product.Sku).ToArray();

    public IReadOnlyList<Product> GetLowStock() =>
        state.Products
            .Where(product => product.Quantity <= product.ReorderLevel)
            .OrderBy(product => product.Quantity - product.ReorderLevel)
            .ToArray();

    public Product FindBySku(string sku) =>
        state.Products.FirstOrDefault(product =>
            product.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase))
        ?? throw new KeyNotFoundException($"Товар с артикулом {sku} не найден.");

    public void Receive(string sku, int quantity)
    {
        ValidateQuantity(quantity);
        FindBySku(sku).Quantity += quantity;
    }

    public void Issue(string sku, int quantity)
    {
        ValidateQuantity(quantity);
        var product = FindBySku(sku);
        if (product.Quantity < quantity)
        {
            throw new InvalidOperationException(
                $"Недостаточный остаток: доступно {product.Quantity} {product.Unit}.");
        }

        product.Quantity -= quantity;
    }

    public void Move(string sku, string targetLocation)
    {
        if (string.IsNullOrWhiteSpace(targetLocation))
        {
            throw new ArgumentException("Адрес ячейки не может быть пустым.", nameof(targetLocation));
        }

        FindBySku(sku).Location = targetLocation.Trim().ToUpperInvariant();
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть больше нуля.");
        }
    }
}


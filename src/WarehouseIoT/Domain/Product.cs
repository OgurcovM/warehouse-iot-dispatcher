namespace WarehouseIoT.Domain;

public sealed class Product
{
    public required string Sku { get; init; }

    public required string Name { get; init; }

    public int Quantity { get; set; }

    public int ReorderLevel { get; init; }

    public required string Location { get; set; }

    public string Unit { get; init; } = "шт.";
}


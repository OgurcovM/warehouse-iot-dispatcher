namespace WarehouseIoT.Core;

public interface IMenuFeature
{
    int Order { get; }

    string Title { get; }

    string Description { get; }

    void Execute(WarehouseContext context);
}


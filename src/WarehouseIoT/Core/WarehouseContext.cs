using WarehouseIoT.Domain;
using WarehouseIoT.Infrastructure;

namespace WarehouseIoT.Core;

public sealed class WarehouseContext
{
    private readonly WarehouseStore _store;

    public WarehouseContext(WarehouseStore store)
    {
        _store = store;
        State = store.Load();
    }

    public WarehouseState State { get; }

    public void Save() => _store.Save(State);
}


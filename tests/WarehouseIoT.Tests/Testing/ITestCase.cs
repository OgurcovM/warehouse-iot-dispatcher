namespace WarehouseIoT.Tests.Testing;

public interface ITestCase
{
    string Name { get; }

    void Run();
}


using System.Text;
using WarehouseIoT.Core;
using WarehouseIoT.Infrastructure;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.Title = "Warehouse IoT Dispatcher";

var options = CommandLineOptions.Parse(args);
var store = new WarehouseStore(options.DataPath);
if (options.ResetData)
{
    store.Reset();
}

var context = new WarehouseContext(store);

if (options.RunDemo)
{
    var demo = PluginCatalog.FindDemoScenario();
    if (demo is null)
    {
        Console.WriteLine("Демонстрационный сценарий еще не подключен.");
        return;
    }

    demo.Run(context);
    context.Save();
    return;
}

if (options.ListFeatures)
{
    foreach (var feature in PluginCatalog.FindMenuFeatures())
    {
        Console.WriteLine($"{feature.Order}: {feature.Title}");
    }

    return;
}

new MenuEngine(PluginCatalog.FindMenuFeatures()).Run(context);


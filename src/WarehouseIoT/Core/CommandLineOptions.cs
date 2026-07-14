namespace WarehouseIoT.Core;

public sealed record CommandLineOptions(
    string DataPath,
    bool ResetData,
    bool RunDemo,
    bool ListFeatures)
{
    public static CommandLineOptions Parse(string[] args)
    {
        var dataPath = Path.Combine("data", "warehouse-state.json");
        var reset = false;
        var demo = false;
        var list = false;

        for (var index = 0; index < args.Length; index++)
        {
            switch (args[index])
            {
                case "--data" when index + 1 < args.Length:
                    dataPath = args[++index];
                    break;
                case "--reset":
                    reset = true;
                    break;
                case "--demo":
                    demo = true;
                    break;
                case "--list":
                    list = true;
                    break;
            }
        }

        return new CommandLineOptions(dataPath, reset, demo, list);
    }
}


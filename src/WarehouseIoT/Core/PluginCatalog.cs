using System.Reflection;

namespace WarehouseIoT.Core;

public static class PluginCatalog
{
    public static IReadOnlyList<IMenuFeature> FindMenuFeatures() =>
        CreateInstances<IMenuFeature>()
            .OrderBy(feature => feature.Order)
            .ToArray();

    public static IDemoScenario? FindDemoScenario() =>
        CreateInstances<IDemoScenario>().SingleOrDefault();

    private static IEnumerable<T> CreateInstances<T>()
    {
        return Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type =>
                typeof(T).IsAssignableFrom(type) &&
                !type.IsAbstract &&
                !type.IsInterface &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .Select(type => (T)Activator.CreateInstance(type)!);
    }
}


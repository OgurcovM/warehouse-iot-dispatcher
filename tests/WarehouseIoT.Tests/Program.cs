using System.Reflection;
using WarehouseIoT.Tests.Testing;

var tests = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(type =>
        typeof(ITestCase).IsAssignableFrom(type) &&
        !type.IsAbstract &&
        !type.IsInterface)
    .Select(type => (ITestCase)Activator.CreateInstance(type)!)
    .OrderBy(test => test.Name)
    .ToArray();

var failed = 0;
Console.WriteLine($"Запуск проверок: {tests.Length}\n");
foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] {test.Name}");
    }
    catch (Exception exception)
    {
        failed++;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[FAIL] {test.Name}: {exception.Message}");
    }
    finally
    {
        Console.ResetColor();
    }
}

Console.WriteLine($"\nУспешно: {tests.Length - failed}; ошибок: {failed}");
Environment.ExitCode = failed == 0 ? 0 : 1;


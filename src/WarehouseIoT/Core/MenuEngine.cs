namespace WarehouseIoT.Core;

public sealed class MenuEngine(IReadOnlyList<IMenuFeature> features)
{
    public void Run(WarehouseContext context)
    {
        if (features.Count == 0)
        {
            Console.WriteLine("Функциональные модули не найдены.");
            return;
        }

        var selectedIndex = 0;
        while (true)
        {
            Draw(selectedIndex);
            var key = Console.ReadKey(intercept: true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = (selectedIndex - 1 + features.Count) % features.Count;
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex = (selectedIndex + 1) % features.Count;
                    break;
                case ConsoleKey.Enter:
                    ExecuteFeature(features[selectedIndex], context);
                    break;
                case ConsoleKey.Escape:
                    context.Save();
                    Console.Clear();
                    Console.WriteLine("Данные сохранены. Работа завершена.");
                    return;
            }
        }
    }

    private void Draw(int selectedIndex)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║      СКЛАДСКОЙ IoT-ДИСПЕТЧЕР — ГЛАВНОЕ МЕНЮ         ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine("  Навигация: ↑/↓   Выбор: Enter   Выход: Esc\n");

        for (var index = 0; index < features.Count; index++)
        {
            var selected = index == selectedIndex;
            if (selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkCyan;
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine($"  {(selected ? "▶" : " ")} {features[index].Title,-45}");
            Console.ResetColor();
        }

        Console.WriteLine($"\n{features[selectedIndex].Description}");
    }

    private static void ExecuteFeature(IMenuFeature feature, WarehouseContext context)
    {
        try
        {
            feature.Execute(context);
            context.Save();
        }
        catch (Exception exception)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {exception.Message}");
            Console.ResetColor();
            ConsoleUi.WaitForKey();
        }
    }
}


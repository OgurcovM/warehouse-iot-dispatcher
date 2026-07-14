using WarehouseIoT.Core;
using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Dispatching;

public sealed class DispatchingFeature : IMenuFeature
{
    public int Order => 30;

    public string Title => "Диспетчерские задания";

    public string Description => "Автоматические реакции на дефицит, климатические отклонения и отказ датчиков.";

    public void Execute(WarehouseContext context)
    {
        var service = new DispatchService(context.State);
        while (true)
        {
            ConsoleUi.Header("Диспетчерские задания");
            Console.WriteLine("1 — сформировать задания по текущим данным");
            Console.WriteLine("2 — показать активные задания");
            Console.WriteLine("3 — создать задание вручную");
            Console.WriteLine("4 — изменить состояние задания");
            Console.WriteLine("5 — показать всю историю");
            Console.WriteLine("0 — вернуться в главное меню");
            Console.Write("\nВыберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var count = service.GenerateAutomaticTasks();
                    ConsoleUi.Success($"Создано новых заданий: {count}.");
                    ConsoleUi.WaitForKey();
                    break;
                case "2":
                    PrintTasks(service.GetTasks());
                    break;
                case "3":
                    CreateManual(service);
                    break;
                case "4":
                    ChangeState(service);
                    break;
                case "5":
                    PrintTasks(service.GetTasks(includeCompleted: true));
                    break;
                case "0":
                    return;
                default:
                    ConsoleUi.Error("Неизвестная команда.");
                    ConsoleUi.WaitForKey();
                    break;
            }
        }
    }

    private static void CreateManual(DispatchService service)
    {
        var description = ConsoleUi.ReadRequired("Описание: ");
        var priority = ReadPriority();
        var task = service.CreateManual(description, priority);
        ConsoleUi.Success($"Задание {ShortId(task.Id)} создано.");
        ConsoleUi.WaitForKey();
    }

    private static void ChangeState(DispatchService service)
    {
        var tasks = service.GetTasks();
        PrintTasks(tasks, wait: false);
        var shortId = ConsoleUi.ReadRequired("Первые 8 символов идентификатора: ");
        var matches = tasks.Where(task => ShortId(task.Id).Equals(shortId, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (matches.Length != 1)
        {
            throw new KeyNotFoundException("Активное задание с таким идентификатором не найдено.");
        }

        Console.WriteLine("1 — взять в работу; 2 — завершить");
        var state = Console.ReadLine() switch
        {
            "1" => TaskState.InProgress,
            "2" => TaskState.Completed,
            _ => throw new ArgumentException("Неизвестное состояние.")
        };
        service.ChangeState(matches[0].Id, state);
        ConsoleUi.Success("Состояние задания изменено.");
        ConsoleUi.WaitForKey();
    }

    private static TaskPriority ReadPriority()
    {
        Console.WriteLine("Приоритет: 1 — низкий; 2 — обычный; 3 — высокий; 4 — критический");
        return Console.ReadLine() switch
        {
            "1" => TaskPriority.Low,
            "2" => TaskPriority.Normal,
            "3" => TaskPriority.High,
            "4" => TaskPriority.Critical,
            _ => throw new ArgumentException("Неизвестный приоритет.")
        };
    }

    private static void PrintTasks(IEnumerable<DispatchTask> tasks, bool wait = true)
    {
        var rows = tasks.ToArray();
        Console.WriteLine("\nID        ПРИОРИТЕТ    СОСТОЯНИЕ      ОПИСАНИЕ");
        Console.WriteLine(new string('─', 92));
        foreach (var task in rows)
        {
            Console.WriteLine(
                $"{ShortId(task.Id),-10}{task.Priority,-13}{task.State,-15}{task.Description}");
        }

        if (rows.Length == 0)
        {
            Console.WriteLine("Заданий нет.");
        }

        if (wait)
        {
            ConsoleUi.WaitForKey();
        }
    }

    private static string ShortId(Guid id) => id.ToString("N")[..8];
}


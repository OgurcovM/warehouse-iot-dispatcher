using WarehouseIoT.Core;
using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Inventory;

public sealed class InventoryFeature : IMenuFeature
{
    public int Order => 10;

    public string Title => "Складской учет";

    public string Description => "Остатки, приемка, отгрузка и адресное перемещение товаров.";

    public void Execute(WarehouseContext context)
    {
        var service = new InventoryService(context.State);
        while (true)
        {
            ConsoleUi.Header("Складской учет");
            Console.WriteLine("1 — показать остатки");
            Console.WriteLine("2 — зарегистрировать приемку");
            Console.WriteLine("3 — зарегистрировать отгрузку");
            Console.WriteLine("4 — переместить товар в другую ячейку");
            Console.WriteLine("5 — показать позиции ниже точки заказа");
            Console.WriteLine("0 — вернуться в главное меню");
            Console.Write("\nВыберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PrintProducts(service.GetAll());
                    break;
                case "2":
                    ChangeQuantity(service.Receive, "Приемка зарегистрирована.");
                    break;
                case "3":
                    ChangeQuantity(service.Issue, "Отгрузка зарегистрирована.");
                    break;
                case "4":
                    Move(service);
                    break;
                case "5":
                    PrintProducts(service.GetLowStock());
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

    private static void ChangeQuantity(Action<string, int> operation, string successMessage)
    {
        var sku = ConsoleUi.ReadRequired("Артикул: ");
        var quantity = ConsoleUi.ReadInt("Количество: ", minimum: 1);
        operation(sku, quantity);
        ConsoleUi.Success(successMessage);
        ConsoleUi.WaitForKey();
    }

    private static void Move(InventoryService service)
    {
        var sku = ConsoleUi.ReadRequired("Артикул: ");
        var location = ConsoleUi.ReadRequired("Новая ячейка: ");
        service.Move(sku, location);
        ConsoleUi.Success("Адрес хранения изменен.");
        ConsoleUi.WaitForKey();
    }

    private static void PrintProducts(IEnumerable<Product> products)
    {
        var rows = products.ToArray();
        Console.WriteLine("\nАРТИКУЛ   НАИМЕНОВАНИЕ                   ОСТАТОК   МИН.   ЯЧЕЙКА");
        Console.WriteLine(new string('─', 72));
        foreach (var product in rows)
        {
            var marker = product.Quantity <= product.ReorderLevel ? "!" : " ";
            Console.WriteLine(
                $"{marker}{product.Sku,-10}{product.Name,-31}{product.Quantity,7}{product.ReorderLevel,7}   {product.Location}");
        }

        if (rows.Length == 0)
        {
            Console.WriteLine("Нет позиций, соответствующих условию.");
        }

        ConsoleUi.WaitForKey();
    }
}


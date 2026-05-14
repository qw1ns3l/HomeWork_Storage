using System;
using HomeWork_Storage.Models;
using HomeWork_Storage.Services;


var warehouse = new WarehouseManager<IInventoryItem>();

warehouse.OnLowStock += LowStockHandler;

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("Умный склад");
    Console.WriteLine("1. Добавить книгу");
    Console.WriteLine("2. Добавить деталь");
    Console.WriteLine("3. Изменить количество");
    Console.WriteLine("4. Удалить товар");
    Console.WriteLine("5. Показать все товары");
    Console.WriteLine("6. Показать товары с низким остатком");
    Console.WriteLine("7. Группировка по категориям");
    Console.WriteLine("8. Общая стоимость склада");
    Console.WriteLine("9. Топ категорий");
    Console.WriteLine("0. Выход");

    Console.Write("Выберите действие: ");

    string? choice = Console.ReadLine();

    Console.WriteLine();

    switch (choice)
    {
        case "1":
            AddBook(warehouse);
            break;

        case "2":
            AddHardware(warehouse);
            break;

        case "3":
            UpdateQuantity(warehouse);
            break;

        case "4":
            RemoveItem(warehouse);
            break;

        case "5":
            ShowAllItems(warehouse);
            break;

        case "6":
            ShowLowStock(warehouse);
            break;

        case "7":
            ShowGroups(warehouse);
            break;

        case "8":
            ShowTotalValue(warehouse);
            break;

        case "9":
            ShowTopCategories(warehouse);
            break;

        case "0":
            isRunning = false;
            break;

        default:
            Console.WriteLine("Неверный пункт меню.");
            break;
    }
}

static void AddBook(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Название книги: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Автор: ");
    string author = Console.ReadLine() ?? "";

    Console.Write("Цена: ");
    decimal.TryParse(Console.ReadLine(), out decimal price);

    Console.Write("Количество: ");
    int.TryParse(Console.ReadLine(), out int quantity);

    var book = new Book(
        name,
        price,
        quantity,
        author);

    warehouse.Add(book);

    Console.WriteLine("Книга добавлена.");
}

static void AddHardware(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Название детали: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Производитель: ");
    string manufacturer = Console.ReadLine() ?? "";

    Console.Write("Цена: ");
    decimal.TryParse(Console.ReadLine(), out decimal price);

    Console.Write("Количество: ");
    int.TryParse(Console.ReadLine(), out int quantity);

    var hardware = new HardwarePart(
        name,
        price,
        quantity,
        manufacturer);

    warehouse.Add(hardware);

    Console.WriteLine("Деталь добавлена.");
}

static void UpdateQuantity(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Название товара: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Новое количество: ");
    int.TryParse(Console.ReadLine(), out int quantity);

    warehouse.UpdateQuantity(name, quantity);
}

static void RemoveItem(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Название товара: ");
    string name = Console.ReadLine() ?? "";

    warehouse.Remove(name);
}

static void ShowAllItems(WarehouseManager<IInventoryItem> warehouse)
{
    var items = warehouse.GetAll();

    foreach (var item in items)
    {
        Console.WriteLine(
            $"{item.Name} | " +
            $"{item.Category} | " +
            $"Количество: {item.Quantity} | " +
            $"Цена: {item.Price}");
    }
}

static void ShowLowStock(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Введите порог: ");

    int.TryParse(Console.ReadLine(), out int threshold);

    var items = warehouse.GetLowStockItems(threshold);

    foreach (var item in items)
    {
        Console.WriteLine(
            $"{item.Name} - Остаток: {item.Quantity}");
    }
}

static void ShowGroups(WarehouseManager<IInventoryItem> warehouse)
{
    var groups = warehouse.GetItemsByCategory();

    foreach (var group in groups)
    {
        Console.WriteLine($"Категория: {group.Key}");

        foreach (var item in group)
        {
            Console.WriteLine($" - {item.Name}");
        }
    }
}

static void ShowTotalValue(WarehouseManager<IInventoryItem> warehouse)
{
    decimal total = warehouse.GetTotalInventoryValue();

    Console.WriteLine($"Общая стоимость: {total}");
}

static void ShowTopCategories(WarehouseManager<IInventoryItem> warehouse)
{
    Console.Write("Сколько категорий показать: ");

    int.TryParse(Console.ReadLine(), out int count);

    var categories =
        warehouse.GetTopCategoriesByValue(count);

    foreach (var category in categories)
    {
        Console.WriteLine(category);
    }
}

static void LowStockHandler(
    string itemName,
    int currentQuantity)
{
    Console.WriteLine(
        $"низкий остаток !!! " +
        $"{itemName} : {currentQuantity}");
}




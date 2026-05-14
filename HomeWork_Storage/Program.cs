using System;

namespace HomeWork_Storage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WarehouseManager<IInventoryItem> warehouse =
                new WarehouseManager<IInventoryItem>();

            warehouse.OnLowStock += ShowLowStockAlert;

            Book book1 = new Book(
                "C# Programming",
                2500,
                10,
                new CategoryInfo("Books", "B01"),
                "Andrew Troelsen");

            HardwarePart hardware1 = new HardwarePart(
                "SSD Samsung",
                8500,
                8,
                new CategoryInfo("Hardware", "H01"),
                "Samsung");


            warehouse.Add(book1);
            warehouse.Add(hardware1);


            Console.WriteLine("все товары\n");

            foreach (IInventoryItem item in warehouse.GetAll())
            {
                Console.WriteLine(item);
                Console.WriteLine("-------------------");
            }

            Console.WriteLine("\nИзменение остатков\n");

            warehouse.UpdateQuantity("SSD Samsung", 4);


            warehouse.OnLowStock -= ShowLowStockAlert;

            Console.WriteLine(
                "\nОтписка от события выполнена.\n");


            // событие 
            warehouse.UpdateQuantity("C# Programming", 2);


            // анализ данных
            Console.WriteLine(
                "\nТовары с низким остатком\n");

            foreach (IInventoryItem item
                in warehouse.GetLowStockItems(5))
            {
                Console.WriteLine(item.Name);
            }


            Console.WriteLine(
                "\nгрупировка по критериям\n");

            foreach (var group
                in warehouse.GetItemsByCategory())
            {
                Console.WriteLine(
                    $"Категория: {group.Key}");

                foreach (IInventoryItem item in group)
                {
                    Console.WriteLine(
                        $"{item.Name} - {item.Quantity}");
                }

                Console.WriteLine();
            }


            Console.WriteLine(
                "общая стоисомть склада\n");

            Console.WriteLine(
                warehouse.GetTotalInventoryValue());


            Console.WriteLine(
                "\nтоп категорий\n");

            foreach (string category
                in warehouse.GetTopCategoriesByValue(2))
            {
                Console.WriteLine(category);
            }

            Console.ReadKey();
        }


        static void ShowLowStockAlert(
            string itemName,
            int currentQuantity)
        {
            Console.WriteLine(
                $"внимание! " +
                $"Товар \"{itemName}\" заканчивается. " +
                $"Осталось: {currentQuantity}");
        }
    }
}

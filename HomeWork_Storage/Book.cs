using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage.Models;

public class Book : IInventoryItem
{
    public string Name { get; }

    public decimal Price { get; }

    public int Quantity { get; set; }

    public CategoryInfo Category { get; }

    public string Author { get; }

    public Book(
        string name,
        decimal price,
        int quantity,
        string author)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ошибка: название книги пустое.");
            return;
        }

        if (price < 0)
        {
            Console.WriteLine("Ошибка: цена не может быть отрицательной.");
            return;
        }

        if (quantity < 0)
        {
            Console.WriteLine("Ошибка: количество не может быть отрицательным.");
            return;
        }

        Name = name;
        Price = price;
        Quantity = quantity;
        Author = author;

        Category = new CategoryInfo("Books", "BOOK");
    }
}

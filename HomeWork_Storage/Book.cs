using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage
{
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
            CategoryInfo category,
            string author)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(
                    "Ошибка: название пустое.");
                return;
            }

            if (price < 0 || quantity < 0)
            {
                Console.WriteLine(
                    "Ошибка: отрицательные значения.");
                return;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
            Author = author;
        }

        public override string ToString()
        {
            return $"Книга: {Name}\n" +
                   $"Автор: {Author}\n" +
                   $"Цена: {Price}\n" +
                   $"Количество: {Quantity}\n" +
                   $"Категория: {Category}";
        }
    }
}

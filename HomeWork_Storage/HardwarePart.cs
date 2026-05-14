using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage
{
    public class HardwarePart : IInventoryItem
    {
        public string Name { get; }

        public decimal Price { get; }

        public int Quantity { get; set; }

        public CategoryInfo Category { get; }

        public string Manufacturer { get; }

        public HardwarePart(
            string name,
            decimal price,
            int quantity,
            CategoryInfo category,
            string manufacturer)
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
            Manufacturer = manufacturer;
        }

        public override string ToString()
        {
            return $"Деталь: {Name}\n" +
                   $"Производитель: {Manufacturer}\n" +
                   $"Цена: {Price}\n" +
                   $"Количество: {Quantity}\n" +
                   $"Категория: {Category}";
        }
    }
}

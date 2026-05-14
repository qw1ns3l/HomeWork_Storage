using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage
{
    public class WarehouseManager<T>
        where T : class, IInventoryItem
    {
        /*
         Использую List<T>, потому что: Для этого проекта достаточно, удобно работать через LINQ, не требуется сложная оптимизация поиска
        */

        private List<T> items =
            new List<T>();


        public event LowStockAlertHandler OnLowStock;


        public void Add(T item)
        {
            items.Add(item);
        }


        public bool Remove(string name)
        {
            T item =
                items.FirstOrDefault(x => x.Name == name);

            if (item != null)
            {
                items.Remove(item);
                return true;
            }

            return false;
        }


        public bool UpdateQuantity(
            string name,
            int newQuantity)
        {
            T item =
                items.FirstOrDefault(x => x.Name == name);

            if (item == null)
            {
                return false;
            }

            item.Quantity = newQuantity;


            if (newQuantity <= 5)
            {
                OnLowStock?.Invoke(
                    item.Name,
                    item.Quantity);
            }

            return true;
        }


        public IEnumerable<T> GetAll()
        {
            return items;
        }

        // LINQ

        public IEnumerable<T>
            GetLowStockItems(int threshold)
        {
            return items
                .Where(x => x.Quantity <= threshold)
                .OrderBy(x => x.Name);
        }


        public IEnumerable<IGrouping<string, T>>
            GetItemsByCategory()
        {
            return items
                .GroupBy(x => x.Category.Name);
        }


        public decimal GetTotalInventoryValue()
        {
            return items
                .Sum(x => x.Price * x.Quantity);
        }


        public IEnumerable<string>
            GetTopCategoriesByValue(int count)
        {
            return items
                .GroupBy(x => x.Category.Name)
                .Select(group => new
                {
                    Category = group.Key,

                    Total =
                        group.Sum(
                            x => x.Price * x.Quantity)
                })
                .OrderByDescending(x => x.Total)
                .Take(count)
                .Select(x => x.Category);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeWork_Storage.Delegates;
using HomeWork_Storage.Models;

namespace HomeWork_Storage.Services;

public class WarehouseManager<T>
    where T : class, IInventoryItem
{

    //Dictionary выбран потому что:
    // Быстрый поиск по имени O(1)
    // Удобное обновление
    // Исключаются дубликаты ключей

    private readonly Dictionary<string, T> _items = new();

    public event LowStockAlertHandler? OnLowStock;

    public bool Add(T item)
    {
        if (_items.ContainsKey(item.Name))
        {
            Console.WriteLine("Товар уже существует.");
            return false;
        }

        _items[item.Name] = item;
        return true;
    }

    public bool Remove(string name)
    {
        if (!_items.ContainsKey(name))
        {
            Console.WriteLine("Товар не найден.");
            return false;
        }

        return _items.Remove(name);
    }

    public bool UpdateQuantity(string name, int newQuantity)
    {
        if (!_items.TryGetValue(name, out T? item))
        {
            Console.WriteLine("Товар не найден.");
            return false;
        }

        if (newQuantity < 0)
        {
            Console.WriteLine("Количество не может быть отрицательным.");
            return false;
        }

        item.Quantity = newQuantity;

        if (newQuantity <= 5)
        {
            OnLowStock?.Invoke(item.Name, item.Quantity);
        }

        return true;
    }

    public IEnumerable<T> GetAll()
    {
        return _items.Values;
    }

    public IEnumerable<T> GetLowStockItems(int threshold)
    {
        return _items.Values
            .Where(x => x.Quantity <= threshold)
            .OrderBy(x => x.Name);
    }

    public IEnumerable<IGrouping<string, T>> GetItemsByCategory()
    {
        return _items.Values
            .GroupBy(x => x.Category.Name);
    }

    public decimal GetTotalInventoryValue()
    {
        return _items.Values
            .Sum(x => x.Price * x.Quantity);
    }

    public IEnumerable<string> GetTopCategoriesByValue(int count)
    {
        return _items.Values
            .GroupBy(x => x.Category.Name)
            .Select(group => new
            {
                Category = group.Key,
                TotalValue = group.Sum(x => x.Price * x.Quantity)
            })
            .OrderByDescending(x => x.TotalValue)
            .Take(count)
            .Select(x => x.Category);
    }
}



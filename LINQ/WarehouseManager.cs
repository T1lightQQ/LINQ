using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public delegate void LowStockAlertHandler(string itemName, int currentQuantity);

    class WarehouseManager<T> where T : class, IInventoryItem
    {
        /*
            Dictionary потому что:

            1. удобно искать по имени
            2. быстрое удаление
            3. имя товара уникальное
        */

        private Dictionary<string, T> items = new Dictionary<string, T>();

        public event LowStockAlertHandler OnLowStock;

        public void Add(T item)
        {
            if (!items.ContainsKey(item.Name))
            {
                items.Add(item.Name, item);
            }
            else
            {
                Console.WriteLine("Item already exists");
            }
        }

        public void Remove(string name)
        {
            if (items.ContainsKey(name))
            {
                items.Remove(name);
            }
            else
            {
                Console.WriteLine("Item not found");
            }
        }

        public void UpdateQuantity(string name, int newQuantity)
        {
            if (items.ContainsKey(name))
            {
                items[name].Quantity = newQuantity;

                if (newQuantity <= 5)
                {
                    OnLowStock?.Invoke(name, newQuantity);
                }
            }
            else
            {
                Console.WriteLine("Item not found");
            }
        }

        public IEnumerable<T> GetAll()
        {
            return items.Values;
        }

        // товары с маленьким остатком
        public IEnumerable<T> GetLowStockItems(int threshold)
        {
            return items.Values
                .Where(x => x.Quantity <= threshold)
                .OrderBy(x => x.Name);
        }

        // группировка по категории
        public IEnumerable<IGrouping<string, T>> GetItemsByCategory()
        {
            return items.Values
                .GroupBy(x => x.Category.Name);
        }

        // общая стоимость
        public decimal GetTotalInventoryValue()
        {
            return items.Values
                .Sum(x => x.Price * x.Quantity);
        }

        // топ категорий
        public IEnumerable<string> GetTopCategoriesByValue(int count)
        {
            return items.Values
                .GroupBy(x => x.Category.Name)
                .Select(x => new
                {
                    Cat = x.Key,
                    Sum = x.Sum(y => y.Price * y.Quantity)
                })
                .OrderByDescending(x => x.Sum)
                .Take(count)
                .Select(x => x.Cat);
        }
    }
}

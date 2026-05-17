namespace LINQ
{
    internal class Program
    {
        static void ShowAlert(string name, int qty)
        {
            Console.WriteLine("МАЛО ТОВАРА: " + name + ", осталось: " + qty);
        }

        static void Main(string[] args)
        {
            CategoryInfo books = new CategoryInfo("Книги", "B1");
            CategoryInfo hardware = new CategoryInfo("Железо", "H1");

            Book b1 = new Book("CSharp", 1000, 10, books);
            Book b2 = new Book("Java", 900, 3, books);

            HardwarePart h1 = new HardwarePart("SSD", 5000, 7, hardware);
            HardwarePart h2 = new HardwarePart("RAM", 3000, 2, hardware);

            WarehouseManager<IInventoryItem> manager =
                new WarehouseManager<IInventoryItem>();

            manager.Add(b1);
            manager.Add(b2);
            manager.Add(h1);
            manager.Add(h2);

            Console.WriteLine("Подписка на событие малого остатка");

            manager.OnLowStock += ShowAlert;

            Console.WriteLine();
            Console.WriteLine("Меняем количество SSD на 4");

            manager.UpdateQuantity("SSD", 4);

            Console.WriteLine();
            Console.WriteLine("Отписка от события");

            manager.OnLowStock -= ShowAlert;

            Console.WriteLine();
            Console.WriteLine("Меняем количество RAM на 1");

            manager.UpdateQuantity("RAM", 1);

            Console.WriteLine();
            Console.WriteLine("Товары с маленьким остатком:");

            var low = manager.GetLowStockItems(5);

            foreach (var item in low)
            {
                Console.WriteLine(
                    item.Name +
                    " | Количество: " +
                    item.Quantity
                );
            }

            Console.WriteLine();
            Console.WriteLine("Группировка товаров по категориям:");

            var groups = manager.GetItemsByCategory();

            foreach (var group in groups)
            {
                Console.WriteLine();
                Console.WriteLine("Категория: " + group.Key);

                foreach (var item in group)
                {
                    Console.WriteLine(
                        item.Name +
                        " | Цена: " +
                        item.Price +
                        " | Количество: " +
                        item.Quantity
                    );
                }
            }

            Console.WriteLine();
            Console.WriteLine("Общая стоимость всех товаров:");

            Console.WriteLine(manager.GetTotalInventoryValue());

            Console.WriteLine();
            Console.WriteLine("Топ категорий по стоимости:");

            var top = manager.GetTopCategoriesByValue(2);

            foreach (var cat in top)
            {
                Console.WriteLine(cat);
            }
        }
    }
}

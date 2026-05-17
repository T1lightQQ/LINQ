using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    class Book : IInventoryItem
    {
        public string Name { get; private set; }

        public decimal Price { get; private set; }

        public int Quantity { get; set; }

        public CategoryInfo Category { get; private set; }

        public Book(string name, decimal price, int quantity, CategoryInfo category)
        {
            if (name == "")
            {
                Console.WriteLine("Book name error");
                return;
            }

            if (price < 0)
            {
                Console.WriteLine("Book price error");
                return;
            }

            if (quantity < 0)
            {
                Console.WriteLine("Book quantity error");
                return;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
    }
}

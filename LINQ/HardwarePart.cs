using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    class HardwarePart : IInventoryItem
    {
        public string Name { get; private set; }

        public decimal Price { get; private set; }

        public int Quantity { get; set; }

        public CategoryInfo Category { get; private set; }

        public HardwarePart(string name, decimal price, int quantity, CategoryInfo category)
        {
            if (name == "")
            {
                Console.WriteLine("Part name error");
                return;
            }

            if (price < 0)
            {
                Console.WriteLine("Part price error");
                return;
            }

            if (quantity < 0)
            {
                Console.WriteLine("Part quantity error");
                return;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
    }
}

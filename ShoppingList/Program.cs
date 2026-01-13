using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList
{
    class Item
    {
        public string Name { get; }
        public int Quantity { get; private set; }
        public decimal Price { get; }

        public Item(string name, int quantity, decimal price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public void UpdateQuantity(int newQuantity)
        {
            Quantity = newQuantity;
        }

        public decimal GetTotal()
        {
            return Quantity * Price;
        }
    }

    class Program
    {
        static void Main()
        {
            List<Item> items = new List<Item>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nChoose action: 1-Add Item 2-Remove Item 3-Update Quantity 4-Show List 5-Exit");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter item name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter quantity: ");
                    int qty = int.Parse(Console.ReadLine());
                    Console.Write("Enter price per unit: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    items.Add(new Item(name, qty, price));
                }
                else if (choice == 2)
                {
                    Console.Write("Enter item name to remove: ");
                    string name = Console.ReadLine();
                    var item = items.FirstOrDefault(i => i.Name == name);
                    if (item != null) items.Remove(item);
                    else Console.WriteLine("Item not found");
                }
                else if (choice == 3)
                {
                    Console.Write("Enter item name to update: ");
                    string name = Console.ReadLine();
                    var item = items.FirstOrDefault(i => i.Name == name);
                    if (item != null)
                    {
                        Console.Write("Enter new quantity: ");
                        int qty = int.Parse(Console.ReadLine());
                        item.UpdateQuantity(qty);
                    }
                    else Console.WriteLine("Item not found");
                }
                else if (choice == 4)
                {
                    decimal total = 0;
                    foreach (var item in items)
                    {
                        Console.WriteLine($"{item.Name} - Qty: {item.Quantity}, Price: {item.Price}, Total: {item.GetTotal()}");
                        total += item.GetTotal();
                    }
                    Console.WriteLine("Grand Total: " + total);
                }
                else if (choice == 5)
                {
                    running = false;
                }
            }
        }
    }
}

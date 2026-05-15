using System;
using System.Collections.Generic;

namespace LostAndFoundSystem
{
    class Item
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Lost or Found
        public string OwnerName { get; set; }

        public void DisplayItem()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Item ID: " + Id);
            Console.WriteLine("Item Name: " + ItemName);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Status: " + Status);
            Console.WriteLine("Owner Name: " + OwnerName);
        }
    }

    class Program
    {
        static List<Item> items = new List<Item>();
        static int itemCounter = 1;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== LOST AND FOUND SYSTEM =====");
                Console.WriteLine("1. Report Lost Item");
                Console.WriteLine("2. Report Found Item");
                Console.WriteLine("3. View All Items");
                Console.WriteLine("4. Search Item");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddItem("Lost");
                        break;

                    case 2:
                        AddItem("Found");
                        break;

                    case 3:
                        ViewItems();
                        break;

                    case 4:
                        SearchItem();
                        break;

                    case 5:
                        Console.WriteLine("Exiting program...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        static void AddItem(string status)
        {
            Console.Clear();
            Console.WriteLine("===== REPORT " + status.ToUpper() + " ITEM =====");

            Item item = new Item();

            item.Id = itemCounter++;

            Console.Write("Enter Item Name: ");
            item.ItemName = Console.ReadLine();

            Console.Write("Enter Description: ");
            item.Description = Console.ReadLine();

            Console.Write("Enter Owner Name: ");
            item.OwnerName = Console.ReadLine();

            item.Status = status;

            items.Add(item);

            Console.WriteLine("\nItem successfully added!");
        }

        static void ViewItems()
        {
            Console.Clear();
            Console.WriteLine("===== ALL ITEMS =====");

            if (items.Count == 0)
            {
                Console.WriteLine("No items available.");
                return;
            }

            foreach (var item in items)
            {
                item.DisplayItem();
            }
        }

        static void SearchItem()
        {
            Console.Clear();
            Console.WriteLine("===== SEARCH ITEM =====");

            Console.Write("Enter Item Name: ");
            string search = Console.ReadLine().ToLower();

            bool found = false;

            foreach (var item in items)
            {
                if (item.ItemName.ToLower().Contains(search))
                {
                    item.DisplayItem();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching item found.");
            }
        }
    }
}
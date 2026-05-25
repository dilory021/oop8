using System;

namespace ProductAccounting
{
    class Program
    {
        static WarehouseManager manager = new WarehouseManager();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Електронний облік товарів ---");
                Console.WriteLine("1. Управління категоріями");
                Console.WriteLine("2. Управління товарами");
                Console.WriteLine("3. Управління постачальниками");
                Console.WriteLine("4. Пошук");
                Console.WriteLine("5. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ManageCategories(); break;
                    case "2": ManageProducts(); break;
                    case "3": ManageSuppliers(); break;
                    case "4": PerformSearch(); break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Помилка: Невірний вибір. Спробуйте ще раз."); break;
                }
            }
        }

        static void ManageCategories()
        {
            Console.WriteLine("\n--- Управління категоріями ---");
            Console.WriteLine("1. Додати категорію");
            Console.WriteLine("2. Переглянути всі");
            Console.Write("Вибір: ");
            
            if (Console.ReadLine() == "1")
            {
                Console.Write("Введіть назву категорії: ");
                string name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    manager.Categories.Add(new Category { Name = name });
                    Console.WriteLine("Успіх: Операція додавання категорії виконана!");
                }
                else Console.WriteLine("Помилка: Назва не може бути порожньою.");
            }
            else
            {
                foreach (var c in manager.Categories) Console.WriteLine($"- {c.Name}");
            }
        }

        static void ManageProducts()
        {
            Console.WriteLine("\n--- Управління товарами ---");
            Console.WriteLine("1. Додати товар");
            Console.WriteLine("2. Переглянути всі");
            Console.Write("Вибір: ");

            if (Console.ReadLine() == "1")
            {
                try
                {
                    Console.Write("Назва товару: ");
                    string name = Console.ReadLine();
                    
                    Console.Write("Ціна: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    Console.Write("Кількість: ");
                    int qty = int.Parse(Console.ReadLine());

                    Console.Write("Опис: ");
                    string desc = Console.ReadLine();

                    manager.Products.Add(new Product { Name = name, Price = price, Quantity = qty, Description = desc });
                    Console.WriteLine("Успіх: Операція додавання товару виконана!");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: Неправильний формат числа. Спробуйте ще раз.");
                }
            }
            else
            {
                foreach (var p in manager.Products) 
                    Console.WriteLine($"- {p.Name} | Ціна: {p.Price} | К-сть: {p.Quantity}");
            }
        }

        static void ManageSuppliers()
        {
            Console.WriteLine("\n--- Управління постачальниками ---");
            Console.Write("1. Додати постачальника\nВибір: ");
            if (Console.ReadLine() == "1")
            {
                Console.Write("Назва компанії: ");
                string name = Console.ReadLine();
                Console.Write("Телефон: ");
                string phone = Console.ReadLine();

                manager.Suppliers.Add(new Supplier { Name = name, Phone = phone });
                Console.WriteLine("Успіх: Операція додавання постачальника виконана!");
            }
        }

        static void PerformSearch()
        {
            Console.Write("\nВведіть слово або цифру для пошуку: ");
            string query = Console.ReadLine();
            manager.SearchAll(query);
        }
    }
}
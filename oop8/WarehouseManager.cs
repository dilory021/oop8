using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductAccounting
{
    public class WarehouseManager
    {
        public List<Category> Categories { get; } = new List<Category>();
        public List<Product> Products { get; } = new List<Product>();
        public List<Supplier> Suppliers { get; } = new List<Supplier>();

        public void SearchAll(string keyword)
        {
            Console.WriteLine($"\n--- Результати пошуку за запитом '{keyword}': ---");
            
            var foundCats = Categories.Where(c => c.ContainsKeyword(keyword)).ToList();
            var foundProds = Products.Where(p => p.ContainsKeyword(keyword)).ToList();
            var foundSups = Suppliers.Where(s => s.ContainsKeyword(keyword)).ToList();

            Console.WriteLine("Категорії: " + (foundCats.Any() ? string.Join(", ", foundCats.Select(c => c.Name)) : "не знайдено"));
            Console.WriteLine("Товари: " + (foundProds.Any() ? string.Join(", ", foundProds.Select(p => p.Name)) : "не знайдено"));
            Console.WriteLine("Постачальники: " + (foundSups.Any() ? string.Join(", ", foundSups.Select(s => s.Name)) : "не знайдено"));
        }
    }
}
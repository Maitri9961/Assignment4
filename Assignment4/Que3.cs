using System;

namespace Assignment4
{
    public class Product : Entity
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }

    internal class Que3
    {
        static void Main(string[] args)
        {
            GenericRepository<Product> repo = new GenericRepository<Product>();

            repo.Add(new Product { Id = 1, Name = "Laptop", Price = 1200 });
            repo.Add(new Product { Id = 2, Name = "Mouse", Price = 25 });

            foreach (var p in repo.GetAll())
                Console.WriteLine($"{p.Id} - {p.Name} (${p.Price})");

            Console.WriteLine("GetById(1): " + repo.GetById(1)?.Name);

            repo.Save();
            Console.ReadLine();
        }
    }
}

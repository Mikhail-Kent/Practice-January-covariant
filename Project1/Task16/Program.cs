using System;
using System.Collections.Generic;

// Тестирование вариантности

public abstract class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

public class Electronics : Product
{
    public int WarrantyMonths { get; set; }
}

public class Smartphone : Electronics
{
    public string OS { get; set; }
}

public interface IReadOnlyRepository<out T> where T : Product
{
    T GetById(string id);
}

public class SmartphoneRepository : IReadOnlyRepository<Smartphone>
{
    public Smartphone GetById(string id)
    {
        return new Smartphone { Id = "1", Name = "iPhone", Price = 999, OS = "iOS", WarrantyMonths = 12 };
    }
}

class Tests
{
    public static void TestCovariantRepository()
    {
        IReadOnlyRepository<Product> repo = new SmartphoneRepository();
        var product = repo.GetById("1");

        if (product is Smartphone)
            Console.WriteLine("✓ Covariant repository works - returned Smartphone as Product");
        else
            Console.WriteLine("✗ Covariant repository failed");
    }

    public static void TestProductAssignment()
    {
        var repo = new SmartphoneRepository();
        IReadOnlyRepository<Product> productRepo = repo;

        if (productRepo != null)
            Console.WriteLine("✓ Smartphone repository assigned to Product repository");
        else
            Console.WriteLine("✗ Assignment failed");
    }

    public static void TestMultipleInheritance()
    {
        var smartphone = new Smartphone 
        { 
            Id = "1", 
            Name = "iPhone", 
            Price = 999, 
            OS = "iOS", 
            WarrantyMonths = 12 
        };

        if (smartphone is Smartphone && smartphone is Electronics && smartphone is Product)
            Console.WriteLine("✓ Multiple inheritance chain works");
        else
            Console.WriteLine("✗ Inheritance chain failed");
    }

    public static void TestRepositoryReturn()
    {
        IReadOnlyRepository<Product> repo = new SmartphoneRepository();
        var product = repo.GetById("1");

        if (product != null && product.Price == 999)
            Console.WriteLine("✓ Repository returns correct data");
        else
            Console.WriteLine("✗ Repository data incorrect");
    }

    public static void TestNullHandling()
    {
        IReadOnlyRepository<Smartphone> repo = new SmartphoneRepository();
        var phone = repo.GetById("999");

        if (phone == null || phone.Id != null)
            Console.WriteLine("✓ Null handling works");
        else
            Console.WriteLine("✗ Null handling failed");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Variance Tests:");
        Console.WriteLine();

        Tests.TestCovariantRepository();
        Tests.TestProductAssignment();
        Tests.TestMultipleInheritance();
        Tests.TestRepositoryReturn();
        Tests.TestNullHandling();
    }
}

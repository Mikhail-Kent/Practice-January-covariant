using System;

// Паттерн Specification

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

public interface ISpecification<in T>
{
    bool IsSatisfiedBy(T item);
}

public class PriceSpecification : ISpecification<Product>
{
    private readonly decimal maxPrice;

    public PriceSpecification(decimal maxPrice) => this.maxPrice = maxPrice;

    public bool IsSatisfiedBy(Product item) => item.Price <= maxPrice;
}

public class WarrantySpecification : ISpecification<Electronics>
{
    private readonly int minMonths;

    public WarrantySpecification(int minMonths) => this.minMonths = minMonths;

    public bool IsSatisfiedBy(Electronics item) => item.WarrantyMonths >= minMonths;
}

public class AndSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> left;
    private readonly ISpecification<T> right;

    public AndSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        this.left = left;
        this.right = right;
    }

    public bool IsSatisfiedBy(T item) => left.IsSatisfiedBy(item) && right.IsSatisfiedBy(item);
}

public class OrSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> left;
    private readonly ISpecification<T> right;

    public OrSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        this.left = left;
        this.right = right;
    }

    public bool IsSatisfiedBy(T item) => left.IsSatisfiedBy(item) || right.IsSatisfiedBy(item);
}

public class NotSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> spec;

    public NotSpecification(ISpecification<T> spec) => this.spec = spec;

    public bool IsSatisfiedBy(T item) => !spec.IsSatisfiedBy(item);
}

class Program
{
    static void Main()
    {
        var price1000 = new PriceSpecification(1000);
        var price2000 = new PriceSpecification(2000);
        var warranty12 = new WarrantySpecification(12);

        var spec1 = new AndSpecification<Electronics>(warranty12, price2000);

        var phone = new Smartphone { Name = "iPhone", Price = 999, WarrantyMonths = 24, OS = "iOS" };
        var laptop = new Smartphone { Name = "Laptop", Price = 1500, WarrantyMonths = 12, OS = "Windows" };

        Console.WriteLine($"iPhone matches: {spec1.IsSatisfiedBy(phone)}");
        Console.WriteLine($"Laptop matches: {spec1.IsSatisfiedBy(laptop)}");

        ISpecification<Product> priceSpec = price1000;
        Console.WriteLine($"iPhone < 1000: {priceSpec.IsSatisfiedBy(phone)}");
    }
}

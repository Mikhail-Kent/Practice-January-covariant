using System;
// Система скидок с контравариантностью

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

public class Laptop : Electronics
{
    public string Processor { get; set; }
}

public interface IDiscountApplicator<in T> where T : Product
{
    decimal ApplyDiscount(T product, decimal discountPercentage);
}

public class ProductDiscountApplicator : IDiscountApplicator<Product>
{
    public decimal ApplyDiscount(Product product, decimal discountPercentage)
    {
        return product.Price * (1 - discountPercentage / 100);
    }
}

class Program
{
    static void Main()
    {
        var applicator = new ProductDiscountApplicator();

        IDiscountApplicator<Smartphone> smartphoneDiscount = applicator;
        var phone = new Smartphone { Name = "iPhone", Price = 999 };
        var discountedPrice = smartphoneDiscount.ApplyDiscount(phone, 20);
        Console.WriteLine($"Smartphone: {phone.Price} -> {discountedPrice}");

        IDiscountApplicator<Laptop> laptopDiscount = applicator;
        var laptop = new Laptop { Name = "MacBook", Price = 2000 };
        var discountedLaptop = laptopDiscount.ApplyDiscount(laptop, 15);
        Console.WriteLine($"Laptop: {laptop.Price} -> {discountedLaptop}");
    }
}

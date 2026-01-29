using System;
using System.Collections.Generic;
using System.Linq;

// полная система обработки заказов со всеми уровнями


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
    public int StorageGB { get; set; }
}

public class Laptop : Electronics
{
    public string Processor { get; set; }
    public int RAM { get; set; }
}

public class Accessory : Product
{
    public string CompatibleWith { get; set; }
}

public interface IReadOnlyRepository<out T> where T : Product
{
    T GetById(string id);
    IEnumerable<T> GetAll();
    IEnumerable<T> FindByPrice(decimal maxPrice);
}

public class ProductRepository : IReadOnlyRepository<Product>
{
    private List<Product> products = new();

    public ProductRepository()
    {
        products.Add(new Smartphone { Id = "1", Name = "iPhone", Price = 999, OS = "iOS", StorageGB = 128 });
        products.Add(new Laptop { Id = "2", Name = "MacBook", Price = 2000, Processor = "M1", RAM = 16 });
        products.Add(new Accessory { Id = "3", Name = "Charger", Price = 50, CompatibleWith = "iPhone" });
    }

    public Product GetById(string id) => products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Product> GetAll() => products;
    public IEnumerable<Product> FindByPrice(decimal maxPrice) => products.Where(p => p.Price <= maxPrice);
}

public class ElectronicsRepository : IReadOnlyRepository<Electronics>
{
    private List<Electronics> products = new();

    public ElectronicsRepository()
    {
        products.Add(new Smartphone { Id = "1", Name = "iPhone", Price = 999, OS = "iOS", StorageGB = 128 });
        products.Add(new Laptop { Id = "2", Name = "MacBook", Price = 2000, Processor = "M1", RAM = 16 });
    }

    public Electronics GetById(string id) => products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Electronics> GetAll() => products;
    public IEnumerable<Electronics> FindByPrice(decimal maxPrice) => products.Where(p => p.Price <= maxPrice);
}

public class SmartphoneRepository : IReadOnlyRepository<Smartphone>
{
    private List<Smartphone> products = new();

    public SmartphoneRepository()
    {
        products.Add(new Smartphone { Id = "1", Name = "iPhone", Price = 999, OS = "iOS", StorageGB = 128 });
        products.Add(new Smartphone { Id = "4", Name = "Samsung", Price = 800, OS = "Android", StorageGB = 256 });
    }

    public Smartphone GetById(string id) => products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Smartphone> GetAll() => products;
    public IEnumerable<Smartphone> FindByPrice(decimal maxPrice) => products.Where(p => p.Price <= maxPrice);
}

public abstract class Order
{
    public string OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public abstract decimal CalculateTotal();
}

public class StandardOrder : Order
{
    public List<Product> Items { get; set; } = new();
    public override decimal CalculateTotal() => Items.Sum(p => p.Price);
}

public class DiscountedOrder : StandardOrder
{
    public decimal DiscountPercentage { get; set; }
    public override decimal CalculateTotal() => base.CalculateTotal() * (1 - DiscountPercentage / 100);
}

public class ExpressOrder : Order
{
    public Product Item { get; set; }
    public decimal ExpressFee { get; set; }
    public override decimal CalculateTotal() => Item.Price + ExpressFee;
}

public class ProcessingResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

public interface IOrderProcessor<in T> where T : Order
{
    ProcessingResult Process(T order);
    bool Validate(T order);
}

public class StandardOrderProcessor : IOrderProcessor<StandardOrder>
{
    public ProcessingResult Process(StandardOrder order)
    {
        return new ProcessingResult { Success = true, Message = "Standard order processed" };
    }

    public bool Validate(StandardOrder order)
    {
        return order.Items.Count > 0;
    }
}

public class DiscountedOrderProcessor : IOrderProcessor<DiscountedOrder>
{
    public ProcessingResult Process(DiscountedOrder order)
    {
        return new ProcessingResult { Success = true, Message = "Discounted order processed" };
    }

    public bool Validate(DiscountedOrder order)
    {
        return order.Items.Count > 0 && order.DiscountPercentage > 0;
    }
}

public class UniversalOrderProcessor : IOrderProcessor<Order>
{
    public ProcessingResult Process(Order order)
    {
        return new ProcessingResult { Success = true, Message = "Order processed universally" };
    }

    public bool Validate(Order order)
    {
        return true;
    }
}

public abstract class Notification
{
    public string Recipient { get; set; }
    public string Message { get; set; }
    public abstract void Send();
}

public class EmailNotification : Notification
{
    public string Subject { get; set; }
    public override void Send() => Console.WriteLine($"Email: {Subject} to {Recipient}");
}

public class SMSNotification : Notification
{
    public string PhoneNumber { get; set; }
    public override void Send() => Console.WriteLine($"SMS to {PhoneNumber}: {Message}");
}

public interface INotificationGenerator<out T> where T : Notification
{
    T GenerateNotification(Order order);
}

public class OrderConfirmationGenerator : INotificationGenerator<EmailNotification>
{
    public EmailNotification GenerateNotification(Order order)
    {
        return new EmailNotification
        {
            Recipient = "user@example.com",
            Subject = "Order Confirmed",
            Message = $"Order {order.OrderId} confirmed"
        };
    }
}

public class ShippingNotificationGenerator : INotificationGenerator<SMSNotification>
{
    public SMSNotification GenerateNotification(Order order)
    {
        return new SMSNotification
        {
            Recipient = "user",
            PhoneNumber = "+1234567890",
            Message = $"Your order {order.OrderId} is shipped"
        };
    }
}

public interface IProductVisitor<in TProduct, out TResult> where TProduct : Product
{
    TResult Visit(TProduct product);
}

public class PriceCalculatorVisitor : IProductVisitor<Product, decimal>
{
    public decimal Visit(Product product) => product.Price;
}

public class DescriptionGeneratorVisitor : IProductVisitor<Product, string>
{
    public string Visit(Product product) => $"{product.Name} - ${product.Price}";
}

public class TaxInfo
{
    public decimal TaxAmount { get; set; }
    public decimal TotalWithTax { get; set; }
}

public class TaxCalculatorVisitor : IProductVisitor<Product, TaxInfo>
{
    public TaxInfo Visit(Product product)
    {
        decimal tax = product.Price * 0.1m;
        return new TaxInfo { TaxAmount = tax, TotalWithTax = product.Price + tax };
    }
}

public interface IProductFactory<out T> where T : Product
{
    T CreateProduct(string name, decimal price);
    T CreateProductWithDiscount(string name, decimal price, decimal discount);
}

public class SmartphoneFactory : IProductFactory<Smartphone>
{
    public Smartphone CreateProduct(string name, decimal price)
    {
        return new Smartphone { Id = Guid.NewGuid().ToString(), Name = name, Price = price, OS = "iOS", StorageGB = 128 };
    }

    public Smartphone CreateProductWithDiscount(string name, decimal price, decimal discount)
    {
        return new Smartphone { Id = Guid.NewGuid().ToString(), Name = name, Price = price * (1 - discount / 100), OS = "iOS", StorageGB = 128 };
    }
}

public class LaptopFactory : IProductFactory<Laptop>
{
    public Laptop CreateProduct(string name, decimal price)
    {
        return new Laptop { Id = Guid.NewGuid().ToString(), Name = name, Price = price, Processor = "M1", RAM = 16 };
    }

    public Laptop CreateProductWithDiscount(string name, decimal price, decimal discount)
    {
        return new Laptop { Id = Guid.NewGuid().ToString(), Name = name, Price = price * (1 - discount / 100), Processor = "M1", RAM = 16 };
    }
}

class Program
{
    static void Main()
    {
        IReadOnlyRepository<Product> productRepo = new SmartphoneRepository();
        var products = productRepo.GetAll();
        Console.WriteLine("Products:");
        foreach (var p in products)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

        var order = new DiscountedOrder { OrderId = "1", OrderDate = DateTime.Now, DiscountPercentage = 10 };
        order.Items.Add(new Smartphone { Name = "iPhone", Price = 999 });

        IOrderProcessor<DiscountedOrder> processor = new UniversalOrderProcessor();
        var result = processor.Process(order);
        Console.WriteLine($"\n{result.Message}");

        INotificationGenerator<Notification> generator = new OrderConfirmationGenerator();
        var notification = generator.GenerateNotification(order);
        notification.Send();

        var priceVisitor = new PriceCalculatorVisitor();
        Console.WriteLine($"\nPrice: {priceVisitor.Visit(new Smartphone { Name = "iPhone", Price = 999 })}");

        IProductFactory<Product> factory = new SmartphoneFactory();
        var smartphone = factory.CreateProduct("iPhone", 999);
        Console.WriteLine($"Created: {smartphone.Name} - ${smartphone.Price}");
    }
}

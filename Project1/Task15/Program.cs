using System;
using System.Collections.Generic;
using System.Linq;

// Сервис обработки заказов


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
    IEnumerable<T> GetAll();
}

public class SmartphoneRepository : IReadOnlyRepository<Smartphone>
{
    private List<Smartphone> products = new();

    public SmartphoneRepository()
    {
        products.Add(new Smartphone { Id = "1", Name = "iPhone", Price = 999, OS = "iOS", WarrantyMonths = 12 });
        products.Add(new Smartphone { Id = "2", Name = "Samsung", Price = 899, OS = "Android", WarrantyMonths = 12 });
    }

    public Smartphone GetById(string id) => products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Smartphone> GetAll() => products;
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

public class ProcessingResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

public interface IOrderProcessor<in T> where T : Order
{
    ProcessingResult Process(T order);
}

public class UniversalOrderProcessor : IOrderProcessor<Order>
{
    public ProcessingResult Process(Order order)
    {
        return new ProcessingResult { Success = true, Message = "Order processed" };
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

public class OrderProcessingService
{
    private readonly IReadOnlyRepository<Product> productRepository;
    private readonly IOrderProcessor<StandardOrder> orderProcessor;

    public OrderProcessingService(
        IReadOnlyRepository<Product> productRepository,
        IOrderProcessor<StandardOrder> orderProcessor)
    {
        this.productRepository = productRepository;
        this.orderProcessor = orderProcessor;
    }

    public ProcessingResult ProcessOrder(StandardOrder order)
    {
        if (!order.Items.Any())
            return new ProcessingResult { Success = false, Message = "Order is empty" };

        return orderProcessor.Process(order);
    }

    public IEnumerable<Product> GetRecommendedProducts()
    {
        return productRepository.GetAll();
    }

    public decimal GetTotalPrice(Product product)
    {
        var visitor = new PriceCalculatorVisitor();
        return visitor.Visit(product);
    }
}

class Program
{
    static void Main()
    {
        IReadOnlyRepository<Product> repository = new SmartphoneRepository();
        IOrderProcessor<StandardOrder> processor = new UniversalOrderProcessor();

        var service = new OrderProcessingService(repository, processor);

        var order = new StandardOrder { OrderId = "1", OrderDate = DateTime.Now };
        foreach (var product in service.GetRecommendedProducts())
        {
            order.Items.Add(product);
        }

        var result = service.ProcessOrder(order);
        Console.WriteLine($"{result.Message}");
        Console.WriteLine($"Total: ${order.CalculateTotal()}");

        foreach (var product in service.GetRecommendedProducts())
        {
            var price = service.GetTotalPrice(product);
            Console.WriteLine($"{product.Name}: ${price}");
        }
    }
}

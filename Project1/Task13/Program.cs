using System;
using System.Collections;
using System.Collections.Generic;

// ковариантные коллекции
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

public interface IReadOnlyProductCollection<out T> : IEnumerable<T> where T : Product
{
    int Count { get; }
    T GetAt(int index);
}

public interface IWriteProductCollection<in T> where T : Product
{
    void Add(T product);
    void Remove(T product);
}

public interface IProductCollection<T> : IReadOnlyProductCollection<T>, IWriteProductCollection<T> where T : Product
{
}

public class ProductCollection<T> : IProductCollection<T> where T : Product
{
    private List<T> items = new();

    public int Count => items.Count;

    public void Add(T product) => items.Add(product);
    public void Remove(T product) => items.Remove(product);

    public T GetAt(int index) => items[index];

    public IEnumerator<T> GetEnumerator() => items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => items.GetEnumerator();
}

class Program
{
    static void Main()
    {
        var phoneCollection = new ProductCollection<Smartphone>();
        phoneCollection.Add(new Smartphone { Name = "iPhone", Price = 999, OS = "iOS" });
        phoneCollection.Add(new Smartphone { Name = "Android", Price = 799, OS = "Android" });

        IReadOnlyProductCollection<Product> readOnly = phoneCollection;
        Console.WriteLine($"Count: {readOnly.Count}");
        
        foreach (var product in readOnly)
            Console.WriteLine($"  {product.Name} - ${product.Price}");
    }
}

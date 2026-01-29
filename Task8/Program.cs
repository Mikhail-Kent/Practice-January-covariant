using System;

// Проблема: IContainer<out T> не может иметь AddItem(T item) метод
// Ответ: Потому что параметр T ковариантен (out) и используется только в возвращаемых значениях

// Решение: разделить интерфейсы на читающий и пишущий

interface IReadContainer<out T>
{
    T GetItem();
}

interface IWriteContainer<in T>
{
    void AddItem(T item);
}

// Объединенный интерфейс
interface IContainer<T> : IReadContainer<T>, IWriteContainer<T>
{
    T GetItem();
    void AddItem(T item);
}

class Animal 
{ 
    public string Name { get; set; } 
}

class Dog : Animal { }

class AnimalContainer : IContainer<Animal>
{
    private Animal item;

    public Animal GetItem() => item;

    public void AddItem(Animal item) => this.item = item;
}

class Program
{
    static void Main()
    {
        var container = new AnimalContainer();
        container.AddItem(new Dog { Name = "Rex" });

        // Ковариантное чтение
        IReadContainer<Animal> readOnly = container;
        Animal animal = readOnly.GetItem();

        Console.WriteLine($"Animal: {animal.Name}");
    }
}

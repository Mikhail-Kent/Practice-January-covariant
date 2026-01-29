using System;
using System.Threading.Tasks;

class Animal 
{ 
    public virtual void Speak() => Console.WriteLine("Animal sound");
}

class Dog : Animal 
{ 
    public override void Speak() => Console.WriteLine("Woof");
}

class Program
{
    static Task<Animal> GetAnimalAsync()
    {
        // Task<Dog> можно присвоить Task<Animal> благодаря ковариантности
        // Преимущество: метод может вернуть более специализированный тип
        return Task.Run<Dog>(() => new Dog());
    }

    static async Task Test()
    {
        // Безопасное присваивание благодаря ковариантности Task<out T>
        Animal animal = await GetAnimalAsync();
        animal.Speak();
    }

    static async Task Main()
    {
        await Test();
    }
}

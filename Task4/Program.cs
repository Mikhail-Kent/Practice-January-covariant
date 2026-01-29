using System;

interface IProducer<out T>
{
    T Produce();
}

class Fruit { }

class Apple : Fruit { }

class AppleProducer : IProducer<Apple>
{
    public Apple Produce() => new Apple();
}

class FruitProducer : IProducer<Fruit>
{
    public Fruit Produce() => new Fruit();
}

class Program
{
    static void Main()
    {
        IProducer<Fruit> fruitProducer = new AppleProducer();
        Fruit fruit = fruitProducer.Produce();
        Console.WriteLine($"Produced: {fruit.GetType().Name}");
    }
}

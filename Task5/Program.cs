using System;
using System.Collections.Generic;

interface IComparer<in T>
{
    int Compare(T x, T y);
}

class Animal 
{ 
    public string Name { get; set; } 
}

class Dog : Animal { }

class AnimalComparer : IComparer<Animal>
{
    public int Compare(Animal x, Animal y) => x.Name.CompareTo(y.Name);
}

class Program
{
    static void Main()
    {
        List<Dog> dogs = new List<Dog> 
        { 
            new Dog { Name = "Rex" }, 
            new Dog { Name = "Buddy" } 
        };

        IComparer<Dog> dogComparer = new AnimalComparer();
        dogs.Sort(dogComparer);

        foreach (var dog in dogs)
        {
            Console.WriteLine(dog.Name);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Task2
{
    interface IAnimal { void Speak(); }

    class Dog : IAnimal { 
        public void Speak() => Console.WriteLine("Woof");
    }

    class Cat : IAnimal { 
        public void Speak() => Console.WriteLine("Meow"); 
    }

    class Program
    {
        static void Main()
        {
            IEnumerable<IAnimal> animals = new List<Dog> { 
                new Dog(), new Dog() 
            };
            foreach (var animal in animals)
            {
                animal.Speak();
            }
        }
    }
}

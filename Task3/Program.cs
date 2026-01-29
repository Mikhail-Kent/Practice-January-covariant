using System;

class Vehicle { }
class Car : Vehicle { }

class Program
{
    static void Main()
    {
        Action<Vehicle> repairVehicle = v => Console.WriteLine($"Repairing {v.GetType().Name}");

        // Задача: объясните, почему это работает
        Action<Car> repairCar = repairVehicle;
        repairCar(new Car());
    }
}

// ответ: Делегат Action<in T> является контравариантным по своему параметру T.
// Action<Vehicle> можно присвоить Action<Car>, потому что делегат, ожидающий Vehicle, может принять Car
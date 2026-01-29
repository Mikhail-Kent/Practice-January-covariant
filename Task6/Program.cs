using System;

class Vehicle 
{ 
    public string Name { get; set; }
}

class Car : Vehicle { }

delegate TResult Func<in T, out TResult>(T arg);

class Program
{
    static void Main()
    {
        // Контравариантность: принимаем Vehicle, хотя ожидаем Car
        Func<Vehicle, string> vehicleToString = v => $"Vehicle: {v.GetType().Name}";
        
        // Ковариантность: возвращаем string, результат совместим
        Func<Car, object> carToObject = vehicleToString;
        
        Car car = new Car { Name = "Tesla" };
        object result = carToObject(car);
        Console.WriteLine(result);
    }
}

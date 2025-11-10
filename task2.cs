using System;

public class Vehicle
{
    public int Speed { get; set; }

    public Vehicle()
    {
        Speed = 0;
    }

    public virtual void Move()
    {
        Console.WriteLine($"Vehicle is moving at {Speed} km/h.");
    }
}

public class Car : Vehicle
{
    public string Model { get; set; }

    public Car(string model) : base()
    {
        Model = model;
    }

    public override void Move()
    {
        Console.WriteLine($"Car Model {Model} is moving at {Speed} km/h");
    }

    public void Move(int newSpeed)
    {
        Speed = newSpeed;
        Console.WriteLine($"Car Model {Model} is moving at {Speed} km/h");
    }
}

public static class Task2Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Task 2 Demo: Vehicle & Car ---");
        Car myCar = new Car("BMW");
        myCar.Move();

        myCar.Move(120);
        Console.WriteLine(new string('-', 30));
    }
}
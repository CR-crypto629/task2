using System;


public interface IWorkable
{
    void Work();
}

public abstract class Employee
{
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }

    public abstract decimal CalculateBonus();
}

public class FullTimeEmployee : Employee, IWorkable
{
    public FullTimeEmployee(string name, decimal salary) : base(name, salary)
    {
    }

    public override decimal CalculateBonus()
    {
        return Salary * 0.20m;
    }

    public void Work()
    {
        Console.WriteLine($"{Name} is working full time.");
    }
}

public class PartTimeEmployee : Employee, IWorkable
{
    public PartTimeEmployee(string name, decimal salary) : base(name, salary)
    {
    }

    public override decimal CalculateBonus()
    {
        return Salary * 0.10m;
    }

    public void Work()
    {
        Console.WriteLine($"{Name} is working part time.");
    }
}

public static class Task3Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Task 3 Demo: Abstraction, Interface, Polymorphism ---");


        Employee emp1 = new FullTimeEmployee("Ahmed", 10000);
        if (emp1 is IWorkable workableEmp1)
        {
            workableEmp1.Work();
        }
        Console.WriteLine($"{emp1.Name} Bonus: {emp1.CalculateBonus():C}"); 

        Employee emp2 = new PartTimeEmployee("Sara", 5000);
        if (emp2 is IWorkable workableEmp2)
        {
            workableEmp2.Work();
        }
        Console.WriteLine($"{emp2.Name} Bonus: {emp2.CalculateBonus():C}"); 
        Console.WriteLine(new string('-', 30));
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Task1Demo.Run();
        Task2Demo.Run();
        Task3Demo.Run();
    }
}
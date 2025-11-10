using System;

public interface IWorkable
{
    void Work();
}

public abstract class Employee : IWorkable
{
    public string Name { get; }
    public double Salary { get; }

    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    public abstract double CalculateBonus();
    public abstract void Work();
}

public class FullTimeEmployee : Employee
{
    public FullTimeEmployee(string name, double salary) : base(name, salary) { }

    public override double CalculateBonus() => Salary * 0.2;
    public override void Work() => Console.WriteLine($"{Name} is working full time.");
}

public class PartTimeEmployee : Employee
{
    public PartTimeEmployee(string name, double salary) : base(name, salary) { }

    public override double CalculateBonus() => Salary * 0.1;
    public override void Work() => Console.WriteLine($"{Name} is working part time.");
}

public class Program
{
    public static void Main()
    {
        Employee emp1 = new FullTimeEmployee("Ahmed", 10000);
        emp1.Work();
        Console.WriteLine($"{emp1.Name} Bonus: {emp1.CalculateBonus()}");

        Employee emp2 = new PartTimeEmployee("Sara", 5000);
        emp2.Work();
        Console.WriteLine($"{emp2.Name} Bonus: {emp2.CalculateBonus()}");
    }
}

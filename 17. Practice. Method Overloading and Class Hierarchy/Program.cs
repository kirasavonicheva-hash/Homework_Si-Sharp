using System;

Rental bike = new Rental();
Console.WriteLine("Задание 1:");
Console.WriteLine(bike.Cost(3)); 
Console.WriteLine(bike.Cost(0));  
Console.WriteLine(bike.Cost(-2)); 
Console.WriteLine(bike.Cost(1));  

Console.WriteLine("Задание 2:");
Console.WriteLine(bike.Cost(3, true));  
Console.WriteLine(bike.Cost(3, false)); 
Console.WriteLine(bike.Cost(0, true));  
Console.WriteLine(bike.Cost(2, true));  
Console.WriteLine();

Rental electricBike = new ElectricRental();
Console.WriteLine("Задание 3:");
Console.WriteLine(electricBike.Cost(3, false)); 
Console.WriteLine(electricBike.Cost(3, true));  
Console.WriteLine(electricBike.Cost(-1, false)); 
Console.WriteLine(electricBike.Cost(-1, true));  
Console.WriteLine();

Console.WriteLine("Сравнение тарифов:");
Rental[] rentals = { new Rental(), new ElectricRental(), new ChildRental() };
int[] durations = { -1, 0, 1, 3 };

Console.WriteLine($"{"Часы, "} {"Обычный, "} {"Со шлемом, "} {"Электро, "} {"Со шлемом, "} {"Детский, "} {"Со шлемом, "}");

foreach (int hours in durations)
{
    Console.Write($"{hours,5}");
    foreach (Rental r in rentals)
    {
        Console.Write($"{r.Cost(hours, false),10} {r.Cost(hours, true),11}");
    }
    Console.WriteLine();
}
Console.WriteLine();

Console.WriteLine("Задание 4:");
Receipt receipt1 = new Receipt(rentals[0].Cost(3, true));  
Receipt receipt2 = new Receipt(rentals[1].Cost(1, false)); 
Receipt totalReceipt = receipt1 + receipt2;                

Console.WriteLine($"Первый чек {receipt1.Amount}");
Console.WriteLine($"Второй чек {receipt2.Amount}");
Console.WriteLine($"Общая сумма {totalReceipt.Amount}");

public class Rental
{
    public virtual int Cost(int hours)
    {
        if (hours <= 0)
            return 0;

        int hourlyRate = 120; 
        return hours * hourlyRate;
    }

    public int Cost(int hours, bool helmet)
    {
        if (hours <= 0)
            return 0;

        int baseCost = Cost(hours);
        return helmet ? baseCost + 50 : baseCost;
    }
}
public class ElectricRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
            return 0;

        return base.Cost(hours) + (hours * 40);
    }
}
public class ChildRental : Rental
{
    public override int Cost(int hours)
    {
        if (hours <= 0)
            return 0;

        return 90 + (hours - 1) * 60;
    }
}

public class Receipt
{
    public int Amount { get; }

    public Receipt(int amount)
    {
        Amount = amount;
    }

    public static Receipt operator +(Receipt a, Receipt b)
    {
        return new Receipt(a.Amount + b.Amount);
    }
}

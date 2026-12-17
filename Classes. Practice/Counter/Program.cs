using System;

class Program
{
    static void Main()
    {
        Counter counter = new Counter();
        
        counter.Increase(5);
        counter.Increase(3);
        Console.WriteLine(counter.Value); 
        
        counter.Reset();
        Console.WriteLine(counter.Value); 

    }
}

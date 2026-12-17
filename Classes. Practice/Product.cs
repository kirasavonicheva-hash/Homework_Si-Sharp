using System;

class Product
{
    public string Name;
    public int Price;
    public int Stock;

    public void Show()
    {
       Console.WriteLine($"{Name} : {Price} руб, на складе {Stock} штук.");
    }
}
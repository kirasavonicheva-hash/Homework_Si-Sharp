Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

Product coffee = new Product();
coffee.Name = "Кофе";
coffee.Price = 450;

Console.WriteLine(tea.IsCheaper(coffee));
Console.WriteLine(coffee.IsCheaper(tea));

class Product
{
    public string Name;
    public int Price;
    public int Stock;

    public bool IsCheaper(Product other)
    {
        return Price < other.Price;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}

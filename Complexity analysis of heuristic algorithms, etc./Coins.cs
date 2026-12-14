using System;

class CoinsProgram
{
    static void Main()
    {
        int[] coins1 = { 1, 3, 4 };
        int target1 = 6;
        Console.WriteLine($"Тест 1: монеты [{string.Join(", ", coins1)}], сумма = {target1}");
        Console.WriteLine($"Жадный алгоритм: {GreedyCoins(coins1, target1)} монет(ы)");
        Console.WriteLine($"Точный перебор:  {ExactCoins(coins1, target1)} монет(ы)\n");

        int[] coins2 = { 1, 5, 7 };
        int target2 = 10;
        Console.WriteLine($"Тест 2 (свой набор): монеты [{string.Join(", ", coins2)}], сумма = {target2}");
        Console.WriteLine($"Жадный алгоритм: {GreedyCoins(coins2, target2)} монет(ы)");
        Console.WriteLine($"Точный перебор:  {ExactCoins(coins2, target2)} монет(ы)");
    }

    static int GreedyCoins(int[] coins, int amount)
    {
        int[] sorted = (int[])coins.Clone();
        Array.Sort(sorted);
        Array.Reverse(sorted); 

        int count = 0;
        foreach (int coin in sorted)
        {
            while (amount >= coin)
            {
                amount -= coin;
                count++;
            }
        }
        return count;
    }
    static int ExactCoins(int[] coins, int rem)
    {
        if (rem == 0) return 0; 
        int best = int.MaxValue;

        foreach (int coin in coins)
        {
            if (coin <= rem)
            {
                int res = ExactCoins(coins, rem - coin);
                if (res != int.MaxValue && res + 1 < best)
                {
                    best = res + 1;
                }
            }
        }
        return best;
    }
}
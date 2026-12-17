using System;

class CoinsProgram
{
    static void Main()
    {
        int[] coins1 = { 4, 3, 1 };
        int target1 = 6;
        SolveAndPrint(coins1, target1);

        int[] coins2 = { 7, 5, 1 };
        int target2 = 10;
        SolveAndPrint(coins2, target2);
    }

    static void SolveAndPrint(int[] coins, int amount)
    {
        Array.Sort(coins);
        Array.Reverse(coins);

        int greedyCount = GreedyCoins(coins, amount);
        int exactCount = ExactCoins(coins, amount);

        Console.WriteLine($"Монеты: [{string.Join(", ", coins)}], Сумма: {amount} -> Жадный: {greedyCount} монет, Точный: {exactCount} монет (промах на {greedyCount - exactCount})");
    }

    static int GreedyCoins(int[] coins, int amount)
    {
        int count = 0;
        int rest = amount;
        foreach (int coin in coins)
        {
            while (rest >= coin)
            {
                rest -= coin;
                count++;
            }
        }
        return rest == 0 ? count : -1;
    }
    static int ExactCoins(int[] coins, int rest)
    {
        if (rest == 0) return 0;
        if (rest < 0) return 1_000_000; 

        int minCoins = 1_000_000;
        foreach (int coin in coins)
        {
            if (coin <= rest)
            {
                int res = 1 + ExactCoins(coins, rest - coin);
                if (res < minCoins)
                    minCoins = res;
            }
        }
        return minCoins;
    }
}

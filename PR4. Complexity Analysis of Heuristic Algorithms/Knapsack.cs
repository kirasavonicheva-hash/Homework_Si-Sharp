using System;
using System.Diagnostics;

class KnapsackProgram
{
    static int n;
    static int capacity;
    static int[] weights;
    static int[] prices;
    enum Criterion
    {
        ByRatio,  
        ByPrice, 
        ByWeight 
    }

    static void Main()
    {
        int[] seeds = { 11, 22, 33, 44, 55 };

        RunExperiment(18, 100, seeds);
        RunExperiment(22, 100, seeds);
        RunExperiment(26, 100, seeds);
        RunExperiment(22, 60, seeds); 
    }

    static void RunExperiment(int itemCount, int maxCap, int[] seeds)
    {
        n = itemCount;
        capacity = maxCap;
        weights = new int[n];
        prices = new int[n];

        Console.WriteLine($"n = {n}, capacity = {capacity}");
        Console.WriteLine("зерно; перебор; жадный кг; %; жадный цена; %; жадный вес; %; время перебора (мс); время жадного (мс)");

        foreach (int seed in seeds)
        {
            Random rnd = new Random(seed);
            for (int i = 0; i < n; i++)
            {
                weights[i] = rnd.Next(5, 30);
                prices[i] = rnd.Next(50, 500);
            }

            var swBrute = Stopwatch.StartNew();
            int best = BestBrute(0, capacity);
            swBrute.Stop();

            var swGreedy = Stopwatch.StartNew();
            int byRatio = Greedy(Criterion.ByRatio);
            swGreedy.Stop();

            int byPrice = Greedy(Criterion.ByPrice);
            int byWeight = Greedy(Criterion.ByWeight);

            double pctRatio = Math.Round(100.0 * byRatio / best, 1);
            double pctPrice = Math.Round(100.0 * byPrice / best, 1);
            double pctWeight = Math.Round(100.0 * byWeight / best, 1);
            double greedyMs = Math.Round(swGreedy.Elapsed.TotalMilliseconds, 4);

            Console.WriteLine($"{seed}; {best}; {byRatio}; {pctRatio}%; {byPrice}; {pctPrice}%; {byWeight}; {pctWeight}%; {swBrute.ElapsedMilliseconds}; {greedyMs}");
        }
    }

    static int BestBrute(int i, int free)
    {
        if (i == n) return 0;

        int skip = BestBrute(i + 1, free);

        int take = 0;
        if (weights[i] <= free)
            take = prices[i] + BestBrute(i + 1, free - weights[i]);

        return take > skip ? take : skip;
    }

    static int Greedy(Criterion mode)
    {
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;

        for (int a = 0; a < n - 1; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                bool needSwap = false;
                if (mode == Criterion.ByRatio)
                {
                    double keyB = (double)prices[order[b]] / weights[order[b]];
                    double keyA = (double)prices[order[a]] / weights[order[a]];
                    needSwap = keyB > keyA; 
                }
                else if (mode == Criterion.ByPrice)
                {
                    needSwap = prices[order[b]] > prices[order[a]]; 
                }
                else if (mode == Criterion.ByWeight)
                {
                    needSwap = weights[order[b]] < weights[order[a]]; 
                }

                if (needSwap)
                {
                    int t = order[a];
                    order[a] = order[b];
                    order[b] = t;
                }
            }
        }

        int total = 0;
        int free = capacity;
        for (int i = 0; i < n && free > 0; i++)
        {
            if (weights[order[i]] <= free)
            {
                total += prices[order[i]];
                free -= weights[order[i]];
            }
        }
        return total;
    }
}
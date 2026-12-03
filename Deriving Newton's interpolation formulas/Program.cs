using System;
using System.Globalization;

class Program
{
    static double[] Diagonal(double[] xs, double[] ys)   
    {
        int n = xs.Length;
        double[] d = (double[])ys.Clone();
        for (int k = 0; k < n - 1; k++)
            for (int i = n - 1; i > k; i--)              
                d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
        return d;                                        
    }

    static double Newton(double[] xs, double[] d, double x)   
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;                              
            w *= (x - xs[k]);                         
        }
        return p;
    }
    static double[] AddPoint(double[] xs, double[] d, double xNew, double yNew)
    {                                                   
        double p = 0, w = 1;                           
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (xNew - xs[k]);                        
        }
        double[] nd = new double[d.Length + 1];
        Array.Copy(d, nd, d.Length);
        nd[d.Length] = (yNew - p) / w;                   
        return nd;
    }

    static double[] AppendNode(double[] xs, double xNew)
    {
        double[] nxs = new double[xs.Length + 1];
        Array.Copy(xs, nxs, xs.Length);
        nxs[xs.Length] = xNew;
        return nxs;
    }

    static string FormatArray(double[] arr)
    {
        string[] parts = new string[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            parts[i] = arr[i].ToString("F4");
        return string.Join("; ", parts);
    }

    static double RungeFunc(double x) => 1.0 / (1.0 + x * x);

    static void Main()
    {
        Console.WriteLine("1.Первый прогон");
        double[] xs1 = { 1, 3, 5 };
        double[] ys1 = { 2, 6, 4 };
        double[] d1 = Diagonal(xs1, ys1);

        Console.WriteLine($"Диагональ разностей: {FormatArray(d1)}");
        Console.WriteLine($"P(2) = {Newton(xs1, d1, 2):F4}; P(4) = {Newton(xs1, d1, 4):F4}; P(6) = {Newton(xs1, d1, 6):F4}");

        Console.Write("Разности в узлах P(xs[i]) - ys[i]: ");
        for (int i = 0; i < xs1.Length; i++)
            Console.Write($"{(Newton(xs1, d1, xs1[i]) - ys1[i]):F4} ");
        Console.WriteLine("\n");

        Console.WriteLine("2.Наращивание точкой");
        double[] d1_4 = AddPoint(xs1, d1, 6, 3);
        double[] xs1_4 = AppendNode(xs1, 6);

        Console.WriteLine($"Новая диагональ: {FormatArray(d1_4)}");
        Console.WriteLine($"P4 в старых узлах (1, 3, 5): {Newton(xs1_4, d1_4, 1):F4}; {Newton(xs1_4, d1_4, 3):F4}; {Newton(xs1_4, d1_4, 5):F4}");
        Console.WriteLine($"P4(2) = {Newton(xs1_4, d1_4, 2):F4}; P4(4) = {Newton(xs1_4, d1_4, 4):F4}; P4(6) = {Newton(xs1_4, d1_4, 6):F4}\n");

        Console.WriteLine("3.Второй прогон");
        double[] xs2 = { 1, 2, 4 };
        double[] ys2 = { 3.5, 4.6, 6.7 };
        double[] d2 = Diagonal(xs2, ys2);

        Console.WriteLine($"Диагональ: {FormatArray(d2)}");
        Console.WriteLine($"P(3) = {Newton(xs2, d2, 3):F4}\n");

        Console.WriteLine("4.Эксперимент 1: Добавление точки (6; 9.8)");
        double[] d2_4 = AddPoint(xs2, d2, 6, 9.8);
        double[] xs2_4 = AppendNode(xs2, 6);

        Console.WriteLine($"Новая диагональ: {FormatArray(d2_4)}");
        double[] testPoints = { 1.5, 3.0, 3.5, 5.0 };
        foreach (double x in testPoints)
        {
            Console.WriteLine($"x = {x:F1}: P3 = {Newton(xs2, d2, x):F4} -> P4 = {Newton(xs2_4, d2_4, x):F4}");
        }
        Console.WriteLine($"Проверка нового узла P4(6) = {Newton(xs2_4, d2_4, 6):F4}\n");

        Console.WriteLine("5.Эксперимент 2: Перестановка узлов");
        double[] xsPerm = { 4, 1, 2 };
        double[] ysPerm = { 6.7, 3.5, 4.6 };
        double[] dPerm = Diagonal(xsPerm, ysPerm);

        Console.WriteLine($"Диагональ после перестановки: {FormatArray(dPerm)}");
        Console.WriteLine($"P(3) = {Newton(xsPerm, dPerm, 3):F4}\n");

        Console.WriteLine("6.Эксперимент 3: Охота на максимум ошибки f(x) = 1/(1 + x^2) на [-5; 5]");
        int[] nValues = { 5, 7, 9, 11, 13, 15, 17, 19, 21 };

        foreach (int n in nValues)
        {
            double[] rXs = new double[n];
            double[] rYs = new double[n];
            double step = 10.0 / (n - 1);

            for (int i = 0; i < n; i++)
            {
                rXs[i] = -5.0 + i * step;
                rYs[i] = RungeFunc(rXs[i]);
            }

            double[] rD = Diagonal(rXs, rYs);
            double maxErr = -1;
            double maxX = -5.0;

            for (double x = -5.0; x <= 5.0001; x += 0.05)
            {
                double err = Math.Abs(Newton(rXs, rD, x) - RungeFunc(x));
                if (err > maxErr)
                {
                    maxErr = err;
                    maxX = x;
                }
            }

            Console.WriteLine($"n = {n,2} Макс. ошибка = {maxErr:F4} в точке x = {maxX:F2}");
        }
    }
}

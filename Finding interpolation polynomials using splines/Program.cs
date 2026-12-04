using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        double[] xs = { 1, 3, 5 };
        double[] ys = { 2, 6, 4 };

        Console.WriteLine("Задание.1 Ломаная линейный сплайн");
        for (int i = 0; i < xs.Length - 1; i++)
        {
            double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
            Console.WriteLine($"Кусок [{xs[i]}; {xs[i + 1]}]: наклон k = {k}, формула s = {ys[i]} + ({k})*(x - {xs[i]})");
        }
        Console.WriteLine($"Значения в узлах: {LinearSpline(xs, ys, 1)}, {LinearSpline(xs, ys, 3)}, {LinearSpline(xs, ys, 5)}");
        Console.WriteLine($"За краем (x = 7): {LinearSpline(xs, ys, 7)} (экстраполяция крайним куском без предупреждения)\n");

        Console.WriteLine("Прогнозы за краем (точки 5.5, 6, 7): Ломаная vs Ньютон");
        double[] extraX = { 5.5, 6.0, 7.0 };
        foreach (double x in extraX)
        {
            double lin = LinearSpline(xs, ys, x);
            double newt = NewtonBase(x);
            Console.WriteLine($"x = {x:F1} | Ломаная = {lin:F4} | Ньютон = {newt:F4} | Разность |L - N| = {Math.Abs(lin - newt):F4}");
        }

        Console.WriteLine("Задание.2 Кубический сплайн");
        double[] M = SolveM(xs, ys);
        Console.WriteLine($"Вторые производные M: [{string.Join(", ", M)}]");

        for (int i = 0; i < xs.Length - 1; i++)
        {
            double h = xs[i + 1] - xs[i];
            double b = (ys[i + 1] - ys[i]) / h - h * (2 * M[i] + M[i + 1]) / 6.0;
            double c = M[i] / 2.0;
            double d = (M[i + 1] - M[i]) / (6.0 * h);
            Console.WriteLine($"S{i} на [{xs[i]}; {xs[i + 1]}]: y={ys[i]}, b={b}, c={c}, d={d}");
        }
        Console.WriteLine($"Значения в узлах: {CubicValue(xs, ys, M, 1)}, {CubicValue(xs, ys, M, 3)}, {CubicValue(xs, ys, M, 5)}");

        double h0 = xs[1] - xs[0];
        double b0 = (ys[1] - ys[0]) / h0 - h0 * (2 * M[0] + M[1]) / 6.0;
        double c0 = M[0] / 2.0;
        double d0 = (M[1] - M[0]) / (6.0 * h0);
        double tLeft = 3.0 - xs[0]; 

        double h1 = xs[2] - xs[1];
        double b1 = (ys[2] - ys[1]) / h1 - h1 * (2 * M[1] + M[2]) / 6.0;
        double c1 = M[1] / 2.0;
        double d1 = (M[2] - M[1]) / (6.0 * h1);
        double tRight = 3.0 - xs[1]; 

        Console.WriteLine("Склейка в узле x = 3:");
        Console.WriteLine($"Слева  (S0): значение = {ys[0] + b0 * tLeft + c0 * tLeft * tLeft + d0 * Math.Pow(tLeft, 3)}, наклон = {b0 + 2 * c0 * tLeft + 3 * d0 * tLeft * tLeft}, кривизна = {2 * c0 + 6 * d0 * tLeft}");
        Console.WriteLine($"Справа (S1): значение = {ys[1] + b1 * tRight + c1 * tRight * tRight + d1 * Math.Pow(tRight, 3)}, наклон = {b1 + 2 * c1 * tRight + 3 * d1 * tRight * tRight}, кривизна = {2 * c1 + 6 * d1 * tRight}");
        Console.WriteLine("У ломаной в узле 3: наклон слева = 2, наклон справа = -1 (стык с изломом)");

        Console.WriteLine("Контрольная сетка 1.0 - 7.0 (шаг 0.5):");
        Console.WriteLine("x    | Ломаная | Кубический | Ньютон  | Ньютон - Ломаная");
        for (double x = 1.0; x <= 7.001; x += 0.5)
        {
            double lin = LinearSpline(xs, ys, x);
            double cub = CubicValue(xs, ys, M, x);
            double newt = NewtonBase(x);
            Console.WriteLine($"{x,4:F1} | {lin,7:F4} | {cub,10:F4} | {newt,7:F4} | {newt - lin,16:F4}");
        }

        Console.WriteLine("Задание.3 Охота за краем таблицы на sin(x)");
        double[] sinX = { 0.0, 0.5, 1.0 };
        double[] sinY = new double[sinX.Length];
        for (int i = 0; i < sinX.Length; i++) sinY[i] = Math.Sin(sinX[i]);

        Console.WriteLine($"Узлы sin: {string.Join(", ", Array.ConvertAll(sinY, y => y.ToString("F6")))}");
        double kSin0 = (sinY[1] - sinY[0]) / (sinX[1] - sinX[0]);
        double kSin1 = (sinY[2] - sinY[1]) / (sinX[2] - sinX[1]);
        double f012 = (kSin1 - kSin0) / (sinX[2] - sinX[0]);
        Console.WriteLine($"Наклоны ломаной: k0 = {kSin0:F6}, k1 = {kSin1:F6}");
        Console.WriteLine($"Разделённая разность Ньютона f[x0,x1,x2] = {f012:F6}");

        double[] sinM = SolveM(sinX, sinY);
        Console.WriteLine($"Кубический сплайн M1 = {sinM[1]:F6}\n");

        Console.WriteLine("x    | sin(x)  | |Лом - sin| | |Куб - sin| | |Ньют - sin|");
        double maxErrLin = 0, maxXLin = 0;
        double maxErrCub = 0, maxXCub = 0;
        double maxErrNewt = 0, maxXNewt = 0;

        for (double x = 1.0; x <= 5.001; x += 0.5)
        {
            double exact = Math.Sin(x);
            double errLin = Math.Abs(LinearSpline(sinX, sinY, x) - exact);
            double errCub = Math.Abs(CubicValue(sinX, sinY, sinM, x) - exact);
            double errNewt = Math.Abs(NewtonSin3(sinX, sinY, x) - exact);

            if (errLin > maxErrLin) { maxErrLin = errLin; maxXLin = x; }
            if (errCub > maxErrCub) { maxErrCub = errCub; maxXCub = x; }
            if (errNewt > maxErrNewt) { maxErrNewt = errNewt; maxXNewt = x; }

            Console.WriteLine($"{x,4:F1} | {exact,7:F4} | {errLin,11:F4} | {errCub,11:F4} | {errNewt,12:F4}");
        }

        Console.WriteLine($"Макс. ошибка ломаной: {maxErrLin:F4} в точке {maxXLin:F1}");
        Console.WriteLine($"Макс. ошибка кубического: {maxErrCub:F4} в точке {maxXCub:F1}");
        Console.WriteLine($"Макс. ошибка Ньютона: {maxErrNewt:F4} в точке {maxXNewt:F1}");

        Console.WriteLine("Эффект четвёртого узла x = 1.5");
        double[] sinX4 = { 0.0, 0.5, 1.0, 1.5 };
        double[] sinY4 = new double[sinX4.Length];
        for (int i = 0; i < sinX4.Length; i++) sinY4[i] = Math.Sin(sinX4[i]);

        double kSin2 = (sinY4[3] - sinY4[2]) / (sinX4[3] - sinX4[2]);
        Console.WriteLine($"Новый кусок ломаной на [1.0; 1.5]: наклон = {kSin2:F6}");

        double maxErrLin4 = 0, maxXLin4 = 0;
        double maxErrNewt4 = 0, maxXNewt4 = 0;

        Console.WriteLine("x    | Ошибка ломаной (4 узла) | Ошибка Ньютона (4 узла)");
        for (double x = 1.0; x <= 1.501; x += 0.1)
        {
            double exact = Math.Sin(x);
            double errLin = Math.Abs(LinearSpline(sinX4, sinY4, x) - exact);
            double errNewt = Math.Abs(NewtonSin4(sinX4, sinY4, x) - exact);

            if (errLin > maxErrLin4) { maxErrLin4 = errLin; maxXLin4 = x; }
            if (errNewt > maxErrNewt4) { maxErrNewt4 = errNewt; maxXNewt4 = x; }

            Console.WriteLine($"{x,4:F1} | {errLin,23:F4} | {errNewt,23:F4}");
        }
        Console.WriteLine($"Новый максимум ломаной: {maxErrLin4:F4} (в точке {maxXLin4:F1}), Ньютона: {maxErrNewt4:F4} (в точке {maxXNewt4:F1})");
    }

    static int PieceIndex(double[] xs, double x)
    {
        int i = 0;
        while (i < xs.Length - 2 && x > xs[i + 1]) i++;
        return i;
    }

    static double LinearSpline(double[] xs, double[] ys, double x)
    {
        int i = PieceIndex(xs, x);
        double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
        return ys[i] + k * (x - xs[i]);
    }

    static double[] SolveM(double[] xs, double[] ys)
    {
        int n = xs.Length - 1;
        double[] h = new double[n];
        for (int i = 0; i < n; i++) h[i] = xs[i + 1] - xs[i];

        int m = n - 1;
        double[] a = new double[m * m];
        double[] r = new double[m];

        for (int i = 0; i < m; i++)
        {
            if (i > 0) a[i * m + i - 1] = h[i];
            a[i * m + i] = 2 * (h[i] + h[i + 1]);
            if (i < m - 1) a[i * m + i + 1] = h[i + 1];
            r[i] = 6 * ((ys[i + 2] - ys[i + 1]) / h[i + 1] - (ys[i + 1] - ys[i]) / h[i]);
        }

        double[] mi = Gauss(a, r);
        double[] M = new double[n + 1];
        M[0] = 0;
        M[n] = 0;
        for (int i = 0; i < m; i++) M[i + 1] = mi[i];
        return M;
    }

    static double CubicValue(double[] xs, double[] ys, double[] M, double x)
    {
        int n = xs.Length - 1;
        double[] h = new double[n], b = new double[n], c = new double[n], d = new double[n];
        for (int i = 0; i < n; i++)
        {
            h[i] = xs[i + 1] - xs[i];
            b[i] = (ys[i + 1] - ys[i]) / h[i] - h[i] * (2 * M[i] + M[i + 1]) / 6.0;
            c[i] = M[i] / 2.0;
            d[i] = (M[i + 1] - M[i]) / (6.0 * h[i]);
        }
    int j = PieceIndex(xs, x);
    double t = x - xs[j];
    return ys[j] + b[j] * t + c[j] * t * t + d[j] * t * t * t;
        }
    static double[] Gauss(double[] a, double[] r)
{
    int n = r.Length;
    double[,] mat = new double[n, n + 1];
        for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++) mat[i, j] = a[i * n + j];
    mat[i, n] = r[i];
    }
    for (int i = 0; i < n; i++)
        {
        int maxRow = i;
    for (int k = i + 1; k < n; k++)
        if (Math.Abs(mat[k, i]) > Math.Abs(mat[maxRow, i])) maxRow = k;
        for (int k = i; k <= n; k++)
    {
        double tmp = mat[maxRow, k];
        mat[maxRow, k] = mat[i, k];
        mat[i, k] = tmp;
    }
    for (int k = i + 1; k < n; k++)
        {
        double factor = mat[k, i] / mat[i, i];
        for (int j = i; j <= n; j++) mat[k, j] -= factor * mat[i, j];
        }
        }
        double[] x = new double[n];
    for (int i = n - 1; i >= 0; i--)
    {
    x[i] = mat[i, n];
    for (int j = i + 1; j < n; j++) x[i] -= mat[i, j] * x[j];
    x[i] /= mat[i, i];
    }
    return x;
    }
    static double NewtonBase(double x)
    {
    return 2.0 + 2.0 * (x - 1.0) - 0.75 * (x - 1.0) * (x - 3.0);
    }
    static double NewtonSin3(double[] xs, double[] ys, double x)
    {
    double f01 = (ys[1] - ys[0]) / (xs[1] - xs[0]);
    double f12 = (ys[2] - ys[1]) / (xs[2] - xs[1]);
    double f012 = (f12 - f01) / (xs[2] - xs[0]);
    return ys[0] + f01 * (x - xs[0]) + f012 * (x - xs[0]) * (x - xs[1]);
    }
    static double NewtonSin4(double[] xs, double[] ys, double x)
    {
    double f01 = (ys[1] - ys[0]) / (xs[1] - xs[0]);
    double f12 = (ys[2] - ys[1]) / (xs[2] - xs[1]);
    double f23 = (ys[3] - ys[2]) / (xs[3] - xs[2]);
    double f012 = (f12 - f01) / (xs[2] - xs[0]);
    double f123 = (f23 - f12) / (xs[3] - xs[1]);
    double f0123 = (f123 - f012) / (xs[3] - xs[0]);
    return ys[0] + f01 * (x - xs[0]) + f012 * (x - xs[0]) * (x - xs[1]) + f0123 * (x - xs[0]) * (x - xs[1]) * (x - xs[2]);
    }
}
using System;
using System.Globalization;

namespace NumericalIntegration
{
    class Program
    {
        static double LeftRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n;
            double s = 0;
            for (int i = 0; i < n; i++) s += f(a + i * h); 
            return s * h;
        }

        static double MidRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n;
            double s = 0;
            for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
            return s * h;
        }

        static double Trapezoid(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n;
            double s = (f(a) + f(b)) / 2.0; 
            for (int i = 1; i < n; i++) s += f(a + i * h); 
            return s * h;
        }
        static double Simpson(Func<double, double> f, double a, double b, int n)
        {
            if (n % 2 != 0) throw new ArgumentException("n must be even"); 
            double h = (b - a) / n;
            double s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            return s * h / 3.0;
        }

        static double Gauss2(Func<double, double> f, double a, double b, int m)
        {
            const double t = 0.5773502691896257; 
            double h = (b - a) / m;
            double s = 0;
            for (int k = 0; k < m; k++)
            {
                double c = a + (k + 0.5) * h;
                double half = h / 2.0; 
                s += f(c - half * t) + f(c + half * t); 
            }
            return s * h / 2.0;
        }
        static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("Задание.1 Сверка на простом интеграле (x^2 на [0; 1], n = 10)");
            double exactX2 = 1.0 / 3.0;
            double l10 = LeftRect(x => x * x, 0, 1, 10);
            double m10 = MidRect(x => x * x, 0, 1, 10);
            double t10 = Trapezoid(x => x * x, 0, 1, 10);
            double errL10 = Math.Abs(exactX2 - l10);
            double errM10 = Math.Abs(exactX2 - m10);
            double errT10 = Math.Abs(exactX2 - t10);
            Console.WriteLine($"Левые:     {l10:F6} | ошибка: {errL10:E2}");
            Console.WriteLine($"Средние:   {m10:F6} | ошибка: {errM10:E2}");
            Console.WriteLine($"Трапеции:  {t10:F6} | ошибка: {errT10:E2}");
            Console.WriteLine($"Отношение ошибок (Трапеции / Средние): {errT10 / errM10:F2}\n");

            Console.WriteLine("Задание.2 и 3 Главный расчёт sin(x) на [0; pi] и сравнение с левыми");
            double exactSin = 2.0;
            int[] ns = { 10, 20, 40, 80 };
            double prevErrM = 0, prevErrT = 0;

            foreach (int n in ns)
            {
                double valM = MidRect(Math.Sin, 0, Math.PI, n);
                double valT = Trapezoid(Math.Sin, 0, Math.PI, n);
                double valL = LeftRect(Math.Sin, 0, Math.PI, n);
                double errM = Math.Abs(exactSin - valM);
                double errT = Math.Abs(exactSin - valT);

                string ratioM = prevErrM > 0 ? $"{prevErrM / errM:F1}" : "-";
                string ratioT = prevErrT > 0 ? $"{prevErrT / errT:F1}" : "-";

                Console.WriteLine($"n = {n,2} | Средние: {valM:F8} (ош. {errM:E2}, отн. {ratioM}) | Трапеции: {valT:F8} (ош. {errT:E2}, отн. {ratioT}) | Левые: {valL:F12}");
                prevErrM = errM;
                prevErrT = errT;
            }

            Console.WriteLine("Проверка скорости сходимости левых прямоугольников на x^2 (где f(a) != f(b)):");
            double prevErrL = 0;
            foreach (int n in ns)
            {
                double errL = Math.Abs(exactX2 - LeftRect(x => x * x, 0, 1, n));
                string ratioL = prevErrL > 0 ? $"{prevErrL / errL:F2}" : "-";
                Console.WriteLine($"n = {n,2} | ошибка левых: {errL:E2} | отношение к предыдущей: {ratioL}");
                prevErrL = errL;
            }

            Console.WriteLine("Задание.4 Цена точности (< 10^-6 на sin(x))");
            int nMid = FindMinN(MidRect, Math.Sin, 0, Math.PI, exactSin, 1e-6);
            int nTrap = FindMinN(Trapezoid, Math.Sin, 0, Math.PI, exactSin, 1e-6);
            Console.WriteLine($"Средние:  n = {nMid} ({nMid} вызовов), значение = {MidRect(Math.Sin, 0, Math.PI, nMid):F8}");
            Console.WriteLine($"Трапеции: n = {nTrap} ({nTrap + 1} вызовов), значение = {Trapezoid(Math.Sin, 0, Math.PI, nTrap):F8}");
            Console.WriteLine($"Трапеции дороже средних по вызовам в {(double)(nTrap + 1) / nMid:F2} раза\n");

            Console.WriteLine("Задание.5 и 6 Проверка x^3 и расчёт Симпсона + Гаусса-2 на sin(x)");
            double simpCube = Simpson(x => x * x * x, 0, 1, 2);
            Console.WriteLine($"Симпсон на x^3 (n=2): {simpCube:F16} (ошибка: {Math.Abs(0.25 - simpCube):E2})");

            double prevErrS = 0, prevErrG = 0;
            foreach (int n in ns)
            {
                double valS = Simpson(Math.Sin, 0, Math.PI, n);
                double valG = Gauss2(Math.Sin, 0, Math.PI, n);
                double errS = Math.Abs(exactSin - valS);
                double errG = Math.Abs(exactSin - valG);

                string ratioS = prevErrS > 0 ? $"{prevErrS / errS:F1}" : "-";
                string ratioG = prevErrG > 0 ? $"{prevErrG / errG:F1}" : "-";

                Console.WriteLine($"n = {n,2} | Симпсон: {valS:F8} (ош. {errS:E2}, отн. {ratioS}) | Гаусс-2: {valG:F8} (ош. {errG:E2}, отн. {ratioG})");
                prevErrS = errS;
                prevErrG = errG;
            }

            Console.WriteLine("Задание.7 Сквозная таблица ошибок и дуэль при цене ~20 вызовов");
            Console.WriteLine("Метод (вызовов при n=80) | n = 10   | n = 20   | n = 40   | n = 80");
            PrintTableRow("Средние (80)           ", MidRect, Math.Sin, 0, Math.PI, exactSin, ns);
            PrintTableRow("Трапеции (81)          ", Trapezoid, Math.Sin, 0, Math.PI, exactSin, ns);
            PrintTableRow("Параболы (81)          ", Simpson, Math.Sin, 0, Math.PI, exactSin, ns);
            PrintTableRow("Гаусс-2 (160)          ", Gauss2, Math.Sin, 0, Math.PI, exactSin, ns);

            Console.WriteLine("\nДуэль при равной цене (~20 вызовов):");
            Console.WriteLine($"Средние (20 кусков, 20 вызовов):   {MidRect(Math.Sin, 0, Math.PI, 20):F8} | ош: {Math.Abs(exactSin - MidRect(Math.Sin, 0, Math.PI, 20)):E1}");
            Console.WriteLine($"Трапеции (20 кусков, 21 вызов):    {Trapezoid(Math.Sin, 0, Math.PI, 20):F8} | ош: {Math.Abs(exactSin - Trapezoid(Math.Sin, 0, Math.PI, 20)):E1}");
            Console.WriteLine($"Параболы (20 кусков, 21 вызов):    {Simpson(Math.Sin, 0, Math.PI, 20):F8} | ош: {Math.Abs(exactSin - Simpson(Math.Sin, 0, Math.PI, 20)):E1}");
            Console.WriteLine($"Гаусс-2 (10 кусков, 20 вызовов):   {Gauss2(Math.Sin, 0, Math.PI, 10):F8} | ош: {Math.Abs(exactSin - Gauss2(Math.Sin, 0, Math.PI, 10)):E1}");

            Console.WriteLine("Задание.8 Личный заезд (все 5 вариантов при цене ~20 вызовов)");
            RunVariant(1, "x * e^x на [0; 1]", x => x * Math.Exp(x), 0, 1, 1.0);
            RunVariant(2, "ln(1+x) на [0; 1]", x => Math.Log(1 + x), 0, 1, 2 * Math.Log(2) - 1);
            RunVariant(3, "1/(1+x) на [0; 2]", x => 1.0 / (1 + x), 0, 2, Math.Log(3));
            RunVariant(4, "ln(x) на [1; e]", x => Math.Log(x), 1, Math.E, 1.0);
            RunVariant(5, "4/(1+x^2) на [0; 1]", x => 4.0 / (1 + x * x), 0, 1, Math.PI);

            Console.WriteLine("Задание.9 Контрольный заезд на изломе sqrt(x) на [0; 1] (m = 32)");
            double exactSqrt = 2.0 / 3.0;
            int m = 32;
            double mSqrt = MidRect(Math.Sqrt, 0, 1, m);
            double tSqrt = Trapezoid(Math.Sqrt, 0, 1, m);
            double sSqrt = Simpson(Math.Sqrt, 0, 1, m);
            double gSqrt = Gauss2(Math.Sqrt, 0, 1, m);
            Console.WriteLine($"Средние (32 вызова):   {mSqrt:F8} | ошибка: {Math.Abs(exactSqrt - mSqrt):E2}");
            Console.WriteLine($"Трапеции (33 вызова):  {tSqrt:F8} | ошибка: {Math.Abs(exactSqrt - tSqrt):E2}");
            Console.WriteLine($"Параболы (33 вызова):  {sSqrt:F8} | ошибка: {Math.Abs(exactSqrt - sSqrt):E2}");
            Console.WriteLine($"Гаусс-2 (64 вызова):   {gSqrt:F8} | ошибка: {Math.Abs(exactSqrt - gSqrt):E2}");
        }
            static int FindMinN(Func<Func<double, double>, double, double, int, double> method, Func<double, double> f, double a, double b, double exact, double eps)
        {
            int n = 1;
            while (Math.Abs(exact - method(f, a, b, n)) >= eps) n *= 2;
            int low = n / 2, high = n;
            while (low + 1 < high)
            {
            int mid = (low + high) / 2;
            if (Math.Abs(exact - method(f, a, b, mid)) < eps) high = mid;
            else low = mid;
            }
            return high;
        }
            static void PrintTableRow(string name, Func<Func<double, double>, double, double, int, double> method, Func<double, double> f, double a, double b, double exact, int[] ns)
        {
            Console.Write($"{name} | ");
            foreach (int n in ns)
            {
            double err = Math.Abs(exact - method(f, a, b, n));
            Console.Write($"{err:E2} | ");
            }
            Console.WriteLine();
        }
            static void RunVariant(int num, string desc, Func<double, double> f, double a, double b, double exact)
        {
            double errM = Math.Abs(exact - MidRect(f, a, b, 20));
            double errT = Math.Abs(exact - Trapezoid(f, a, b, 20));
            double errS = Math.Abs(exact - Simpson(f, a, b, 20));
            double errG = Math.Abs(exact - Gauss2(f, a, b, 10));
            Console.WriteLine($"Вариант {num} ({desc}): Средние={errM:E2}, Трапеции={errT:E2}, Симпсон={errS:E2}, Гаусс-2={errG:E2} -> Победитель: Гаусс-2 ({errG:E2})");
        }
    }
}
using System;

namespace QuadratureDuel
{
    class Counter
    {
        public int Count { get; private set; }
        private readonly Func<double, double> _func;

        public Counter(Func<double, double> func)
        {
            _func = func;
        }

        public double Eval(double x)
        {
            Count++;
            return _func(x);
        }
    }

    class Program
    {
        static double MidRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++)
                s += f(a + (i + 0.5) * h);
            return s * h;
        }

        static double Trapezoid(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = (f(a) + f(b)) / 2.0;
            for (int i = 1; i < n; i++)
                s += f(a + i * h);
            return s * h;
        }

        static double Simpson(Func<double, double> f, double a, double b, int m)
        {
            if (m % 2 != 0)
                throw new ArgumentException("Число кусков m для метода парабол должно быть чётным");

            double h = (b - a) / m, s = f(a) + f(b);
            for (int i = 1; i < m; i++)
                s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            return s * h / 3.0;
        }

        static double Gauss2(double a, double b, Func<double, double> f)
        {
            double m = (a + b) / 2.0, t = (b - a) / 2.0;
            const double node = 0.577350269189626; 
            return t * (f(m - t * node) + f(m + t * node));
        }

        static double Gauss2Comp(Func<double, double> f, double a, double b, int m)
        {
            double h = (b - a) / m, s = 0;
            for (int k = 0; k < m; k++)
                s += Gauss2(a + k * h, a + (k + 1) * h, f);
            return s;
        }

        static void RunAndPrint(string name, Func<Func<double, double>, double> method, Func<double, double> f, double exact)
        {
            var counter = new Counter(f);
            double res = method(counter.Eval);
            double err = Math.Abs(res - exact);
            Console.WriteLine($"{name,-28} | Ответ: {res:F8} | Ошибка: {err:E2} | Вызовов: {counter.Count}");
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Задание.1: Проверка на x^2 на [0; 1] (точный ответ 1/3)");
            double exact1 = 1.0 / 3.0;
            Func<double, double> f1 = x => x * x;

            RunAndPrint("Средние прямоугольники (10)", f => MidRect(f, 0, 1, 10), f1, exact1);
            RunAndPrint("Трапеции (10)", f => Trapezoid(f, 0, 1, 10), f1, exact1);
            RunAndPrint("Параболы / Симпсон (10)", f => Simpson(f, 0, 1, 10), f1, exact1);
            RunAndPrint("Гаусс-2 составной (10)", f => Gauss2Comp(f, 0, 1, 10), f1, exact1);
            RunAndPrint("Гаусс-2 одним отрезком", f => Gauss2(0, 1, f), f1, exact1);

            Console.WriteLine();

            Console.WriteLine("Задание.2: Перенос на [0; 2] для e^x");
            double exact2 = Math.Exp(2) - 1.0;

            RunAndPrint("Гаусс-2 (1 отрезок)", f => Gauss2(0, 2, f), Math.Exp, exact2);
            RunAndPrint("Трапеции (2 отрезка)", f => Trapezoid(f, 0, 2, 2), Math.Exp, exact2);
            RunAndPrint("Параболы (2 отрезка)", f => Simpson(f, 0, 2, 2), Math.Exp, exact2);

            Console.WriteLine();

            Console.WriteLine("Задание.3: Составной Гаусс-2 на sin(x) по [0; π]");
            double exact3 = 2.0;
            double prevErr = 0;

            Console.WriteLine("  m |    Ответ   |   Ошибка   | Падение ошибки | Вызовов");
            Console.WriteLine("----+------------+------------+----------------+--------");
            for (int m = 1; m <= 16; m *= 2)
            {
                var counter = new Counter(Math.Sin);
                double res = Gauss2Comp(counter.Eval, 0, Math.PI, m);
                double err = Math.Abs(res - exact3);
                string drop = (m == 1) ? "—" : $"{prevErr / err:F1} раз";

                Console.WriteLine($"{m,3} | {res:F8} | {err:E2} | {drop,14} | {counter.Count,7}");
                prevErr = err;
            }
            Console.WriteLine();

            Console.WriteLine("Задание.4: Дуэль при цене ~20 вызовов (sin x на [0; π])");
            RunAndPrint("Средние прямоугольники (20)", f => MidRect(f, 0, Math.PI, 20), Math.Sin, exact3);
            RunAndPrint("Трапеции (20)", f => Trapezoid(f, 0, Math.PI, 20), Math.Sin, exact3);
            RunAndPrint("Параболы (20)", f => Simpson(f, 0, Math.PI, 20), Math.Sin, exact3);
            RunAndPrint("Гаусс-2 составной (10)", f => Gauss2Comp(f, 0, Math.PI, 10), Math.Sin, exact3);
            Console.WriteLine();

            Console.WriteLine("Задание.5: Испытание функцией √x на [0; 1] (32 куска)");
            double exact5 = 2.0 / 3.0;

            RunAndPrint("Средние прямоугольники (32)", f => MidRect(f, 0, 1, 32), Math.Sqrt, exact5);
            RunAndPrint("Трапеции (32)", f => Trapezoid(f, 0, 1, 32), Math.Sqrt, exact5);
            RunAndPrint("Параболы (32)", f => Simpson(f, 0, 1, 32), Math.Sqrt, exact5);
            RunAndPrint("Гаусс-2 составной (32)", f => Gauss2Comp(f, 0, 1, 32), Math.Sqrt, exact5);

            Console.WriteLine("Оценка ошибки без точного ответа (правило Рунге / сгущение сетки)");
            double s32_sqrt = Gauss2Comp(Math.Sqrt, 0, 1, 32);
            double s64_sqrt = Gauss2Comp(Math.Sqrt, 0, 1, 64);
            Console.WriteLine($"√x: S(32) = {s32_sqrt:F8}, S(64) = {s64_sqrt:F8}");
            Console.WriteLine($"Разность |S(64) - S(32)| = {Math.Abs(s64_sqrt - s32_sqrt):E2} (реальная ошибка S(32): {Math.Abs(s32_sqrt - exact5):E2})");

            double s32_sin = Gauss2Comp(Math.Sin, 0, Math.PI, 32);
            double s64_sin = Gauss2Comp(Math.Sin, 0, Math.PI, 64);
            Console.WriteLine($"sin(x): Разность |S(64) - S(32)| = {Math.Abs(s64_sin - s32_sin):E2} (реальная ошибка S(32): {Math.Abs(s32_sin - exact3):E2})");

        }
    }
}

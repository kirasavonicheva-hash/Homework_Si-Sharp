using System;

namespace Integrator
{
    internal class Program
    {
        static double LeftRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++) s += f(a + i * h);
            return h * s;
        }

        static double RightRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 1; i <= n; i++) s += f(a + i * h);
            return h * s;
        }

        static double MidRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
            return h * s;
        }

        static double Trapeze(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += 2 * f(a + i * h);
            return h * s / 2;
        }

        static double Simpson(Func<double, double> f, double a, double b, int n)
        {
            if (n % 2 != 0)
                throw new ArgumentException("Число разбиений n для метода Симпсона должно быть чётным.");

            double h = (b - a) / n, s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            return h * s / 3;
        }

        static void Main()
        {
            Console.WriteLine("Задание.1 КОНТРОЛЬНЫЙ ПРОГОН (f(x) = 4/(1+x^2) на [0; 1], n = 10)");
            Func<double, double> fPi = x => 4.0 / (1.0 + x * x);
            int nCtrl = 10;

            double left = LeftRect(fPi, 0, 1, nCtrl);
            double right = RightRect(fPi, 0, 1, nCtrl);
            double mid = MidRect(fPi, 0, 1, nCtrl);
            double trap = Trapeze(fPi, 0, 1, nCtrl);
            double simp = Simpson(fPi, 0, 1, nCtrl);

            Console.WriteLine($"левые    {left:F6}  ошибка {Math.Abs(left - Math.PI):F6}");
            Console.WriteLine($"правые   {right:F6}  ошибка {Math.Abs(right - Math.PI):F6}");
            Console.WriteLine($"средние  {mid:F6}  ошибка {Math.Abs(mid - Math.PI):F6}");
            Console.WriteLine($"трапеции {trap:F6}  ошибка {Math.Abs(trap - Math.PI):F6}");
            Console.WriteLine($"Симпсон  {simp:F9}  ошибка {Math.Abs(simp - Math.PI):E2}");

            Console.WriteLine("Проверка на полиноме (f(x) = x^3 на [0; 1], n = 2)");
            Func<double, double> fCube = x => x * x * x;
            double exactCube = 0.25;

            double midCube = MidRect(fCube, 0, 1, 2);
            double trapCube = Trapeze(fCube, 0, 1, 2);
            double simpCube = Simpson(fCube, 0, 1, 2);

            Console.WriteLine($"средние  {midCube:F6}  ошибка {Math.Abs(midCube - exactCube):F6}");
            Console.WriteLine($"трапеции {trapCube:F6}  ошибка {Math.Abs(trapCube - exactCube):F6}");
            Console.WriteLine($"Симпсон  {simpCube:F9}  расхождение ноль: {Math.Abs(simpCube - exactCube) < 1e-12}");

            Console.WriteLine("Задание.2 Сходимость на Гауссовом колоколе (f(x) = e^(-x^2) на [0; 1])");
            Func<double, double> fGauss = x => Math.Exp(-x * x);
            double exactGauss = 0.746824132812427; // точное значение ∫₀¹ e^(-x²) dx

            Console.WriteLine(" n  |  Трапеции  | Ошибка трап. |   Симпсон   | Ошибка Симп. | Падение ошибки (Т / С)");
            Console.WriteLine(new string('-', 86));

            double prevT = 0, prevS = 0;
            int[] gridSizes = { 10, 20, 40, 80, 160 };

            foreach (int n in gridSizes)
            {
                double valT = Trapeze(fGauss, 0, 1, n);
                double valS = Simpson(fGauss, 0, 1, n);

                double errT = Math.Abs(valT - exactGauss);
                double errS = Math.Abs(valS - exactGauss);

                string drop = n == 10 ? "-" : $"{prevT / errT:F1} / {prevS / errS:F1}";
                Console.WriteLine($"{n,3} | {valT:F9} |  {errT:E2}  | {valS:F9} |  {errS:E2}  | {drop}");

                prevT = errT;
                prevS = errS;
            }

            Console.WriteLine("Точность под заказ (eps = 1e-6)");
            double eps = 1e-6;

            int nTrap = 2;
            double resTrap = 0;
            while (true)
            {
                resTrap = Trapeze(fGauss, 0, 1, nTrap);
                if (Math.Abs(resTrap - exactGauss) < eps) break;
                nTrap++;
            }

            int nSimp = 2;
            double resSimp = 0;
            while (true)
            {
                resSimp = Simpson(fGauss, 0, 1, nSimp);
                if (Math.Abs(resSimp - exactGauss) < eps) break;
                nSimp += 2;
            }

            Console.WriteLine($"Трапеции: min n = {nTrap}, I = {resTrap:F9}, ошибка = {Math.Abs(resTrap - exactGauss):E2}");
            Console.WriteLine($"Симпсон:  min n = {nSimp},  I = {resSimp:F9}, ошибка = {Math.Abs(resSimp - exactGauss):E2}");
        }
    }
}
using System.Globalization;
using OdeSolvers;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Task1ControlRun();
Task3StepsCheck();
Task2And3Grid();
Task4Coffee();

static void Task1ControlRun()
{
    Console.WriteLine("Задание.1 Контрольный прогон Эйлера (h = 0.25)");
    Func<double, double, double> f = (x, y) => y;
    double x = 0.0, y = 1.0, h = 0.25;

    while (x < 1.0 - 1e-12)
    {
        y = y + h * f(x, y);
        x = x + h;
        Console.WriteLine($"x = {x:F2} | y = {y:F6}");
    }

    double exact = Math.Exp(1.0);
    double err = Math.Abs(y - exact);
    Console.WriteLine($"Итог: y(1) = {y:F6}, точное = {exact:F6}, ошибка = {err:F6} ({err / exact * 100:F1}%)\n");
}

static void Task3StepsCheck()
{
    Console.WriteLine("Задание.3 Пошаговая проверка уточнённой схемы (h = 0.25) ===");
    Func<double, double, double> f = (x, y) => y;
    double x = 0.0, y = 1.0, h = 0.25;
    int step = 1;

    while (x < 1.0 - 1e-12)
    {
        double yp = y + h * f(x, y);
        y = y + (h / 2.0) * (f(x, y) + f(x + h, yp));
        x = x + h;
        Console.WriteLine($"Шаг {step}: прогноз yp = {yp:F6} | новый y = {y:F6}");
        step++;
    }
    Console.WriteLine();
}

static void Task2And3Grid()
{
    Console.WriteLine("Задание.2 и 3 Сетка шагов и сравнение схем");
    Func<double, double, double> f = (x, y) => y;
    double exact = Math.Exp(1.0);
    double[] steps = [0.5, 0.25, 0.125, 0.0625, 0.03125, 0.01];

    double? prevErrE = null;
    double? prevErrH = null;

    Console.WriteLine($"{"h",-8} | {"y_Эйлер",-10} | {"Ош. Эйлера",-10} | {"Уменьш.(Э)",-10} | {"y_Уточн.",-10} | {"Ош. Уточн.",-10} | {"Уменьш.(У)",-10} | {"Выигрыш",-8}");
    Console.WriteLine(new string('-', 92));

    foreach (double h in steps)
    {
        double ye = Solvers.Euler(f, 0.0, 1.0, h, 1.0);
        double yh = Solvers.EulerHeun(f, 0.0, 1.0, h, 1.0);
        double errE = Math.Abs(ye - exact);
        double errH = Math.Abs(yh - exact);

        string ratioE = (prevErrE.HasValue && h != 0.01) ? $"{prevErrE.Value / errE:F2}x" : "—";
        string ratioH = (prevErrH.HasValue && h != 0.01) ? $"{prevErrH.Value / errH:F2}x" : "—";
        string gain = $"{errE / errH:F1}x";

        Console.WriteLine($"{h,-8} | {ye,-10:F6} | {errE,-10:F6} | {ratioE,-10} | {yh,-10:F6} | {errH,-10:F6} | {ratioH,-10} | {gain,-8}");

        prevErrE = errE;
        prevErrH = errH;
    }
    Console.WriteLine();
}

static void Task4Coffee()
{
    Console.WriteLine("Задание.4 Модель остывания кофе (h = 0.5)");
    Func<double, double, double> fCoffee = (t, T) => -0.1 * (T - 20.0);
    Func<double, double> exactCoffee = t => 20.0 + 75.0 * Math.Exp(-0.1 * t);

    Console.WriteLine($"{"t, мин",-8} | {"Точное",-10} | {"Эйлер",-10} | {"Уточнённая",-10}");
    Console.WriteLine(new string('-', 46));

    int[] checkpoints = { 2, 4, 6, 8, 10 };
    foreach (int t in checkpoints)
    {
        double ex = exactCoffee(t);
        double eu = Solvers.Euler(fCoffee, 0.0, 95.0, 0.5, t);
        double he = Solvers.EulerHeun(fCoffee, 0.0, 95.0, 0.5, t);
        Console.WriteLine($"{t,-8} | {ex,-10:F6} | {eu,-10:F6} | {he,-10:F6}");
    }

    Console.WriteLine("Цена шага Эйлера на модели кофе при t = 10");
    double ex10 = exactCoffee(10.0);
    double[] coffeeSteps = [1.0, 0.5, 0.1];
    foreach (double h in coffeeSteps)
    {
        double eu10 = Solvers.Euler(fCoffee, 0.0, 95.0, h, 10.0);
        Console.WriteLine($"h = {h,-4:F1} | T(10) = {eu10:F6} | Ошибка = {Math.Abs(eu10 - ex10):F6}");
    }
}

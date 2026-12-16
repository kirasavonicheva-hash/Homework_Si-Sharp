using System;

const double EndTime = 10.0;
const double InitialTemp = 20.0;
const double Threshold = 50.0;

Console.WriteLine("Эксперемент.1: Постоянная температура воздуха (60 °C)");
int[] stepsExp1 = { 5, 10, 20 };
foreach (int n in stepsExp1)
{
    RunSimulation(n, isConstantAir: true);
}

Console.WriteLine("Эксперемент.2: Плавный нагрев воздуха (+2 °C/мин)");
int[] stepsExp2 = { 5, 10 };
foreach (int n in stepsExp2)
{
    RunSimulation(n, isConstantAir: false);
}

static void RunSimulation(int n, bool isConstantAir)
{
    double h = EndTime / n;
    double tempEuler = InitialTemp;
    double tempRk4 = InitialTemp;

    double? first50Euler = null;
    double? first50Rk4 = null;

    Console.WriteLine($"Прогон при n = {n} (шаг h = {h:F2} мин)");
    Console.WriteLine("Время (мин) | Воздух (°C) | Эйлер (°C) |   RK4 (°C)");
    Console.WriteLine($"{0.0,11:F1} | {Air(0.0, isConstantAir),11:F4} | {tempEuler,10:F4} | {tempRk4,10:F4}");

    for (int i = 0; i < n; i++)
    {
        double t = i * h;
        double nextT = (i + 1) * h;

        tempEuler = EulerStep(t, tempEuler, h, isConstantAir);
        if (first50Euler == null && tempEuler >= Threshold)
        {
            first50Euler = nextT;
        }

        tempRk4 = Rk4Step(t, tempRk4, h, isConstantAir);
        if (first50Rk4 == null && tempRk4 >= Threshold)
        {
            first50Rk4 = nextT;
        }

        Console.WriteLine($"{nextT,11:F1} | {Air(nextT, isConstantAir),11:F4} | {tempEuler,10:F4} | {tempRk4,10:F4}");
    }

    double exact = isConstantAir
        ? 60.0 - 40.0 * Math.Exp(-EndTime / 5.0)
        : 10.0 + 2.0 * EndTime + 10.0 * Math.Exp(-EndTime / 5.0);

    double errEuler = Math.Abs(tempEuler - exact);
    double errRk4 = Math.Abs(tempRk4 - exact);

    string reachEuler = first50Euler.HasValue ? $"{first50Euler:F1} мин" : "порог не достигнут";
    string reachRk4 = first50Rk4.HasValue ? $"{first50Rk4:F1} мин" : "порог не достигнут";

    Console.WriteLine($"Итоги на t = {EndTime} мин (точное значение: {exact:F8} °C):");
    Console.WriteLine($"  Эйлер : {tempEuler:F8} °C | Ошибка: {errEuler:F8} °C | Порог 50 °C: {reachEuler}");
    Console.WriteLine($"  RK4   : {tempRk4:F8} °C | Ошибка: {errRk4:F8} °C | Порог 50 °C: {reachRk4}");

    if (!isConstantAir)
    {
        double airEnd = Air(EndTime, false);
        Console.WriteLine($"  Отставание от воздуха: Эйлер на {airEnd - tempEuler:F4} °C, RK4 на {airEnd - tempRk4:F4} °C");
    }
    Console.WriteLine();
}

static double Air(double t, bool isConstantAir) => isConstantAir ? 60.0 : 20.0 + 2.0 * t;

static double Rate(double t, double temp, bool isConstantAir) => (Air(t, isConstantAir) - temp) / 5.0;

static double EulerStep(double t, double temp, double h, bool isConstantAir)
{
    return temp + h * Rate(t, temp, isConstantAir);
}

static double Rk4Step(double t, double temp, double h, bool isConstantAir)
{
    double k1 = Rate(t, temp, isConstantAir);
    double k2 = Rate(t + h / 2.0, temp + h * k1 / 2.0, isConstantAir);
    double k3 = Rate(t + h / 2.0, temp + h * k2 / 2.0, isConstantAir);
    double k4 = Rate(t + h, temp + h * k3, isConstantAir);

    return temp + h * (k1 + 2.0 * k2 + 2.0 * k3 + k4) / 6.0;
}
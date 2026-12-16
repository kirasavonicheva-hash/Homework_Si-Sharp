using System;

class Program
{
    static int total = 0;
    static int passed = 0;
    static int failed = 0;

    static void Main()
    {
        Console.WriteLine("Тестирование");

        Console.WriteLine("Тестирование CalcDelivery");
        Check("CalcDelivery: базовый (2 кг, обычн)", 250, CalcDelivery(2, false));
        Check("CalcDelivery: базовый (10 кг, обычн)", 350, CalcDelivery(10, false));
        Check("CalcDelivery: базовый (30 кг, срочн)", 1140, CalcDelivery(30, true));

        Check("CalcDelivery [Класс]: вес <= 0 (-3, обычн)", -1, CalcDelivery(-3, false));
        Check("CalcDelivery [Класс]: 1-5 кг (3, обычн)", 250, CalcDelivery(3, false));
        Check("CalcDelivery [Класс]: 1-5 кг (3, срочн)", 500, CalcDelivery(3, true));
        Check("CalcDelivery [Класс]: 6-20 кг (7, обычн)", 350, CalcDelivery(7, false));
        Check("CalcDelivery [Класс]: 6-20 кг (7, срочн)", 700, CalcDelivery(7, true));
        Check("CalcDelivery [Класс]: > 20 кг (25, обычн)", 570, CalcDelivery(25, false));
        Check("CalcDelivery [Класс]: > 20 кг (25, срочн)", 1140, CalcDelivery(25, true));

        Check("CalcDelivery [Граница 0]: вес -1", -1, CalcDelivery(-1, false));
        Check("CalcDelivery [Граница 0]: вес 0", -1, CalcDelivery(0, false));
        Check("CalcDelivery [Граница 0]: вес 1", 250, CalcDelivery(1, false));
        Check("CalcDelivery [Граница 5]: вес 4", 250, CalcDelivery(4, false));
        Check("CalcDelivery [Граница 5]: вес 5", 250, CalcDelivery(5, false));
        Check("CalcDelivery [Граница 5]: вес 6", 350, CalcDelivery(6, false));
        Check("CalcDelivery [Граница 20]: вес 19", 350, CalcDelivery(19, false));
        Check("CalcDelivery [Граница 20]: вес 20", 350, CalcDelivery(20, false));
        Check("CalcDelivery [Граница 20]: вес 21", 570, CalcDelivery(21, false));

        Console.WriteLine("Тестирование Grade");
        Check("Grade: базовый (90)", "5", Grade(90));
        Check("Grade: базовый (75)", "4", Grade(75));

        Check("Grade [Класс]: < 0 (-10)", "Ошибка", Grade(-10));
        Check("Grade [Класс]: 0-49 (25)", "2", Grade(25));
        Check("Grade [Класс]: 50-69 (60)", "3", Grade(60));
        Check("Grade [Класс]: 70-84 (77)", "4", Grade(77));
        Check("Grade [Класс]: 85-100 (92)", "5", Grade(92));
        Check("Grade [Класс]: > 100 (110)", "Ошибка", Grade(110));

        Check("Grade [Граница 0]: -1", "Ошибка", Grade(-1));
        Check("Grade [Граница 0]: 0", "2", Grade(0));
        Check("Grade [Граница 0]: 1", "2", Grade(1));
        Check("Grade [Граница 50]: 49", "2", Grade(49));
        Check("Grade [Граница 50]: 50", "3", Grade(50));
        Check("Grade [Граница 50]: 51", "3", Grade(51));
        Check("Grade [Граница 70]: 69", "3", Grade(69));
        Check("Grade [Граница 70]: 70", "4", Grade(70));
        Check("Grade [Граница 70]: 71", "4", Grade(71));
        Check("Grade [Граница 85]: 84", "4", Grade(84));
        Check("Grade [Граница 85]: 85", "5", Grade(85));
        Check("Grade [Граница 85]: 86", "5", Grade(86));
        Check("Grade [Граница 100]: 99", "5", Grade(99));
        Check("Grade [Граница 100]: 100", "5", Grade(100));
        Check("Grade [Граница 100]: 101", "Ошибка", Grade(101));

        Console.WriteLine("Тестирование CheckPassword");
        Check("CheckPassword: базовый (Abcdef12)", true, CheckPassword("Abcdef12"));

        Check("CheckPassword [Класс]: < 8 симв (Ab1)", false, CheckPassword("Ab1"));
        Check("CheckPassword [Класс]: >= 8 без цифры (Abcdefgh)", false, CheckPassword("Abcdefgh"));
        Check("CheckPassword [Класс]: с цифрой, без заглавной (abcdef12)", false, CheckPassword("abcdef12"));
        Check("CheckPassword [Класс]: валидный (abcDef12)", true, CheckPassword("abcDef12"));

        Check("CheckPassword [Граница длины 7]", false, CheckPassword("Abcdef1"));
        Check("CheckPassword [Граница длины 8]", true, CheckPassword("Abcdef12"));
        Check("CheckPassword [Граница длины 9]", true, CheckPassword("Abcdef123"));
        Check("CheckPassword [Заглавная первая]", true, CheckPassword("Abcdef12"));
        Check("CheckPassword [Заглавная средняя]", true, CheckPassword("abcdEf12"));
        Check("CheckPassword [Заглавная последняя]", true, CheckPassword("abcdef1G"));
        Check("CheckPassword [Негатив: пустая строка]", false, CheckPassword(""));
        CheckSafeNullPassword();

        Console.WriteLine("Тестирование EstimateDays (реализация «как есть»)");
        Check("EstimateDays [Негатив]: -5 км, обычн", -1, EstimateDays(-5, false));
        Check("EstimateDays [Граница 0]: -1 км, обычн", -1, EstimateDays(-1, false));
        Check("EstimateDays [Граница 0]: 0 км, обычн", 1, EstimateDays(0, false));
        Check("EstimateDays [Класс 0-100]: 50 км, обычн", 1, EstimateDays(50, false));
        Check("EstimateDays [Класс 0-100]: 50 км, срочн", 1, EstimateDays(50, true));
        Check("EstimateDays [Граница 100]: 100 км, обычн", 1, EstimateDays(100, false));
        Check("EstimateDays [Граница 100]: 100 км, срочн", 1, EstimateDays(100, true));
        Check("EstimateDays [Граница 100]: 101 км, обычн", 2, EstimateDays(101, false));
        Check("EstimateDays [Граница 100]: 101 км, срочн", 1, EstimateDays(101, true));
        Check("EstimateDays [Класс 101-500]: 300 км, обычн", 2, EstimateDays(300, false));
        Check("EstimateDays [Граница 500]: 500 км, обычн", 2, EstimateDays(500, false));
        Check("EstimateDays [Граница 500]: 501 км, обычн", 4, EstimateDays(501, false));
        Check("EstimateDays [Граница 500]: 501 км, срочн", 2, EstimateDays(501, true));
        Check("EstimateDays [Класс 501-2000]: 1000 км, обычн", 4, EstimateDays(1000, false));
        Check("EstimateDays [Граница 2000]: 2000 км, обычн", 4, EstimateDays(2000, false));
        Check("EstimateDays [Граница 2000]: 2000 км, срочн", 2, EstimateDays(2000, true));
        Check("EstimateDays [Граница 2000]: 2001 км, обычн", 7, EstimateDays(2001, false));
        Check("EstimateDays [Граница 2000]: 2001 км, срочн", 4, EstimateDays(2001, true));

        Console.WriteLine($"\nИТОГО ПРОВЕРОК: {total} | Прошло (ЗЕЛЁНЫЙ): {passed} | Расхождений (КРАСНЫЙ): {failed}");
    }

    static void Check(string name, int expected, int actual)
    {
        total++;
        if (expected == actual)
        {
            passed++;
            Console.WriteLine($"[ОК] {name}");
        }
        else
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] {name} | Ожидалось: {expected} | Пришло: {actual}");
        }
    }

    static void Check(string name, string expected, string actual)
    {
        total++;
        if (expected == actual)
        {
            passed++;
            Console.WriteLine($"[ОК] {name}");
        }
        else
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] {name} | Ожидалось: \"{expected}\" | Пришло: \"{actual}\"");
        }
    }

    static void Check(string name, bool expected, bool actual)
    {
        total++;
        if (expected == actual)
        {
            passed++;
            Console.WriteLine($"[ОК] {name}");
        }
        else
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] {name} | Ожидалось: {expected} | Пришло: {actual}");
        }
    }

    static void CheckSafeNullPassword()
    {
        total++;
        try
        {
            bool res = CheckPassword(null);
            if (!res)
            {
                passed++;
                Console.WriteLine("[ОК] CheckPassword [Негатив: null]");
            }
            else
            {
                failed++;
                Console.WriteLine($"[РАСХОЖДЕНИЕ] CheckPassword [Негатив: null] | Ожидалось: False | Пришло: {res}");
            }
        }
        catch (Exception ex)
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] CheckPassword [Негатив: null] | Ожидалось: False | Пришло: Исключение {ex.GetType().Name}");
        }
    }

    static int CalcDelivery(int weight, bool isUrgent)
    {
        if (weight <= 0) return -1;
        int price = 250;
        if (weight > 5) price += 100;
        if (weight > 20)
        {
            price += 250;
            price = (int)(price * 0.95);
        }
        if (isUrgent) price *= 2;
        return price;
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score > 85) return "5"; 
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }

    static bool CheckPassword(string password)
    {
        if (password.Length < 8) return false; 
        bool hasDigit = false;
        bool hasUpper = false;
        foreach (char c in password)
    {
        if (char.IsDigit(c)) hasDigit = true;
        if (char.IsUpper(c)) hasUpper = true;
    }
        return hasDigit && hasUpper;
    }
            static int EstimateDays(int distanceKm, bool express)
    {
        int days;
        if (distanceKm < 100) days = 1;
        else if (distanceKm <= 500) days = 2;
        else if (distanceKm < 2000) days = 4;
        else days = 7;
        if (express) days = days / 2;
        return days;
    }
    }
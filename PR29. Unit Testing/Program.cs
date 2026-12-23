using System;

class Program
{
    static int passed = 0; 
    static int total = 0; 

    static void Main()
    {
        TestInt("3 кг, обычная", CalcDelivery(3, false), 250);
        TestInt("3 кг, срочная", CalcDelivery(3, true), 500);
        TestInt("7 кг, обычная", CalcDelivery(7, false), 350);
        TestInt("7 кг, срочная", CalcDelivery(7, true), 700);
        TestInt("25 кг, обычная", CalcDelivery(25, false), 570);
        TestInt("25 кг, срочная", CalcDelivery(25, true), 1140);
        TestInt("Отрицательный вес (-3 кг)", CalcDelivery(-3, false), -1);

        TestStr("Короткий пароль (5 символов)", CheckPassword("a1b2c"), "Короткий пароль");
        TestStr("Пароль без цифры", CheckPassword("abcdefgh"), "Нет цифры");
        TestStr("Пароль без заглавной буквы", CheckPassword("a1b2c3d4"), "Нет заглавной буквы");
        TestStr("Корректный пароль (заглавная в середине)", CheckPassword("a1b2cD3f"), "OK");

        TestStr("Отрицательный балл (-5)", Grade(-5), "Ошибка");
        TestStr("Оценка 2 (30 баллов)", Grade(30), "2");
        TestStr("Оценка 3 (60 баллов)", Grade(60), "3");
        TestStr("Оценка 4 (75 баллов)", Grade(75), "4");
        TestStr("Оценка 5 (90 баллов)", Grade(90), "5");
        TestStr("Граница пятёрки (85 баллов)", Grade(85), "5");

        Console.WriteLine("Основной пакетик: " + passed + " из " + total + " тестов пройдено");
        Console.WriteLine();

        passed = 0;
        total = 0;

        TestInt("Граница веса: 0 кг", CalcDelivery(0, false), -1);
        TestInt("Граница веса: 5 кг (первый тариф)", CalcDelivery(5, false), 250);
        TestInt("Граница веса: 6 кг (второй тариф)", CalcDelivery(6, false), 350);
        TestInt("Граница веса: 20 кг (второй тариф)", CalcDelivery(20, false), 350);
        TestInt("Граница веса: 21 кг (третий тариф + скидка)", CalcDelivery(21, false), 570);

        TestStr("Граница балла: 49 - 2", Grade(49), "2");
        TestStr("Граница балла: 50 - 3", Grade(50), "3");
        TestStr("Граница балла: 69 - 3", Grade(69), "3");
        TestStr("Граница балла: 70 - 4", Grade(70), "4");
        TestStr("Граница балла: 84 - 4", Grade(84), "4");
        TestStr("Граница балла: 85 - 5", Grade(85), "5");
        TestStr("Граница балла: 100 - 5", Grade(100), "5");
        TestStr("Граница балла: 101 - Ошибка", Grade(101), "Ошибка");

        TestStr("Граница пароля: 7 символов", CheckPassword("a1b2c3d"), "Короткий пароль");
        TestStr("Граница пароля: 8 символов (без заглавной)", CheckPassword("a1b2c3d4"), "Нет заглавной буквы");

        Console.WriteLine("Граничные тестики: " + passed + " из " + total + " тестиков пройдено");
    }

    static int CalcDelivery(int weight, bool urgent)
    {
        if (weight <= 0) return -1;

        int price;
        if (weight <= 5)
            price = 250;
        else if (weight <= 20)
            price = 350;
        else
            price = 600 * 95 / 100; 

        return urgent ? price * 2 : price;
    }

    static string CheckPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return "Короткий пароль";

        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsDigit(password[i]))
            {
                hasDigit = true;
                break;
            }
        }
        if (!hasDigit) return "Нет цифры";

        bool hasUpper = false;
        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsUpper(password[i]))
            {
                hasUpper = true;
                break;
            }
        }
        if (!hasUpper) return "Нет заглавной буквы";

        return "Ок ";
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score < 50) return "2";
        if (score < 70) return "3";
        if (score < 85) return "4"; 
        return "5";
    }

    static void TestInt(string name, int got, int expected)
    {
        total++;
        if (got == expected)
        {
            passed++;
            Console.WriteLine("Oк " + name);
        }
        else
            Console.WriteLine("Провал " + name + ": ожидалось " + expected + ", получено " + got);
    }

    static void TestStr(string name, string got, string expected)
    {
        total++;
        if (got == expected)
        {
            passed++;
            Console.WriteLine("Oк " + name);
        }
        else
            Console.WriteLine("Провал " + name + ": ожидалось \"" + expected + "\", получено \"" + got + "\"");
    }
}
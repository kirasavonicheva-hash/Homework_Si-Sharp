using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Тестирование CalcDelivery");
        string[] dNames = {
            "№1: вес 3, обычная (база)",
            "№2: вес 5, обычная (граница 5)",
            "№3: вес 6, обычная (граница 6, >5)",
            "№4: вес 20, обычная (граница 20)",
            "№5: вес 21, обычная (граница 21, >20)",
            "№6: вес 3, срочная (express = true)",
            "№7: вес 0, обычная (негативный вход, граница 0)",
            "№8: вес -3, обычная (негативный вход, <0)"
        };
        int[]  dWeights = { 3, 5, 6, 20, 21, 3, 0, -3 };
        bool[] dExpress = { false, false, false, false, false, true, false, false };
        int[]  dExpect  = { 200, 200, 300, 300, 550, 400, -1, -1 };

        for (int i = 0; i < dNames.Length; i++)
            Check(dNames[i], CalcDelivery(dWeights[i], dExpress[i]), dExpect[i]);

        Console.WriteLine("Тестирование CheckPassword");
        string[] pNames = {
            "№1: длина 7 (граница <8)",
            "№2: длина 8, только строчные (граница 8, нет цифры)",
            "№3: длина 8, нет заглавной (есть цифра)",
            "№4: длина 8, заглавная первая, есть цифра",
            "№5: длина 8, заглавная в середине, есть цифра",
            "№6: вход null (аварийное завершение)"
        };
        string[] pInputs = {
            "abc1234",
            "abcdefgh",
            "abcdefg1",
            "Abcdefg1",
            "abcdefG1",
            null
        };
        string[] pExpect = {
            "Короткий пароль",
            "Нет цифры",
            "Нет заглавной буквы",
            "OK",
            "OK",
            "NullReferenceException"
        };

        for (int i = 0; i < pNames.Length; i++)
        {
            try
            {
                CheckStr(pNames[i], CheckPassword(pInputs[i]), pExpect[i]);
            }
            catch (NullReferenceException)
            {
                CheckStr(pNames[i], "NullReferenceException", pExpect[i]);
            }
        }

        Console.WriteLine("Тестирование Grade");
        string[] gNames = {
            "№1: оценка -1 (граница <0)",
            "№2: оценка 0 (граница 0, оценка 2)",
            "№3: оценка 49 (граница 49, оценка 2)",
            "№4: оценка 50 (граница 50, оценка 3)",
            "№5: оценка 69 (граница 69, оценка 3)",
            "№6: оценка 70 (граница 70, оценка 4)",
            "№7: оценка 84 (граница 84, оценка 4)",
            "№8: оценка 85 (граница 85, оценка 5)",
            "№9: оценка 100 (граница 100, оценка 5)",
            "№10: оценка 101 (граница >100)"
        };
        int[]    gInputs = { -1, 0, 49, 50, 69, 70, 84, 85, 100, 101 };
        string[] gExpect = { "Ошибка", "2", "2", "3", "3", "4", "4", "5", "5", "Ошибка" };

        for (int i = 0; i < gNames.Length; i++)
            CheckStr(gNames[i], Grade(gInputs[i]), gExpect[i]);
    }

    static void Check(string name, int got, int expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось " + expected + ", получено " + got);
    }

    static void CheckStr(string name, string got, string expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось " + expected + ", получено " + got);
    }

    static int CalcDelivery(int weightKg, bool express)
    {
        int price = 200;
        if (weightKg > 5) price = price + 100;
        if (weightKg > 20) price = price + 250;
        if (express) price = price * 2;
        return price;
    }

    static string CheckPassword(string password)
    {
        if (password.Length < 8) return "Короткий пароль";
        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
            if (char.IsDigit(password[i])) hasDigit = true;
        if (!hasDigit) return "Нет цифры";
        if (char.IsUpper(password[0])) return "OK";
        return "Нет заглавной буквы";
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score > 85) return "5";
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }
}

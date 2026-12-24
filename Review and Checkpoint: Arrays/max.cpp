#include <iostream>
#include <windows.h>

int main()
{
    SetConsoleOutputCP(CP_UTF8);
    SetConsoleCP(CP_UTF8);

    int a[5] = {5, 3, 12, 8, 9};
    //int a[5] = {5, 3, 12, 8, 9}; - Максимум: 12, Позиция: 2
    //int a[4] = {8, 2, 10, 1}; - Максимум: 10, Позиция: 2, в чикле for меняеться значение на 4 а не 5 для вывода
    //int a[3] = {7, 7, 7}; - Максимум: 7, Позиция: 0

    int best = a[0];
    int pos = 0;

    for (int i = 1; i < 5; i++) //Заместо 5, 4
    {
        if (a[i] > best)        // точка останова
        {
            best = a[i];
            pos = i;
        }
    }

    std::cout << "Максимум: " << best << std::endl;
    std::cout << "Позиция: " << pos << std::endl;
    return 0;
}
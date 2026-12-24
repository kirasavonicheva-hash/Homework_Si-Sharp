#include <iostream>
#include <windows.h>

int main()
{
    SetConsoleOutputCP(CP_UTF8);
    SetConsoleCP(CP_UTF8);

    const int SIZE = 6; //нужно было объявить размер массива
    int a[SIZE] = {12, 5, 8, 20, 7, 4};

    int sum = 0;

    for (int i = 0; i < SIZE; i++) // i < SIZE 
    {
        sum += a[i];
    }

    std::cout << "Сумма элементов: " << sum << std::endl;
    return 0;
}
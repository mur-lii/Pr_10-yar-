using System;

namespace Matrix
{
    class Program
    {
        static void Main()
        {
            try
            {
                int[,] a = new int[3, 4];
                Random rnd = new Random();

                Console.WriteLine("Как заполнить матрицу?");
                Console.WriteLine("1 - случайно");
                Console.WriteLine("2 - вручную");
                Console.Write("Ваш выбор: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 4; j++)
                            a[i, j] = rnd.Next(-10, 11);
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Введите элементы матрицы 3x4:");
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"a[{i},{j}] = ");
                            a[i, j] = int.Parse(Console.ReadLine());
                        }
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                    return;
                }

                // вывод исходной матрицы
                Console.WriteLine("\nИсходная матрица:");
                PrintMatrix(a);

                // преобразование: последний элемент = сумма предыдущих
                for (int i = 0; i < 3; i++)
                {
                    int sum = 0;
                    for (int j = 0; j < 3; j++)
                        sum += a[i, j];
                    a[i, 3] = sum;
                }

                // вывод результата
                Console.WriteLine("\nПреобразованная матрица:");
                PrintMatrix(a);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }

        static void PrintMatrix(int[,] a)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
        }
    }
}
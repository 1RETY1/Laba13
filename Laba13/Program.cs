using System;

namespace Laba13
{
    internal class Program
    {
        // Ограничение нужно, чтобы глубина рекурсии (до корня из N) не привела к переполнению стека
        private const int MaxNumber = 1000000;
        private static readonly PrimeNumberAlgorithm _primeNumberAlgorithm = new PrimeNumberAlgorithm();

        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №13");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (11)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine("11. Является ли натуральное число простым (рекурсия)");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 11:
                    RunTask11();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (11).");
                    break;
            }
        }
        // ЗАДАЧА 11: Простое ли число
        private static void RunTask11()
        {
            Console.WriteLine("Задача 11: Является ли натуральное число простым");
            Console.Write($"Введите натуральное число N (не больше {MaxNumber}): ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0 || number > MaxNumber)
            {
                Console.WriteLine("Ошибка: нужно ввести натуральное число в допустимых пределах.");
                return;
            }
            if (_primeNumberAlgorithm.IsPrime(number))
            {
                Console.WriteLine($"Ответ: да, {number} - простое число.");
            }
            else
            {
                Console.WriteLine($"Ответ: нет, {number} - не простое число.");
            }
        }
    }
}
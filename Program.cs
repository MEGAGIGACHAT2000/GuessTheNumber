using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

class GuessNumber
{
    static int attempts = 0;
    static int maxNumber = 200;
    static int score = 0;

    static void Main()
    {
        Console.WriteLine("ИГРА УГАДАЙ ЧИСЛО");

        while (true)
        {
            Console.WriteLine("\nВыберите уровень");
            Console.WriteLine("1. Легкий (1-50, 10 попыток)");
            Console.WriteLine("2. Средний (1-100, 7 попыток)");
            Console.WriteLine("3. Сложный (1-200, 5 попыток)");
            Console.WriteLine("4. Выход");

            string choice = Console.ReadLine();

            if (choice == "4") break;

            switch (choice)
            {
                case "1": StartGame(50, 10); break;
                case "2": StartGame(100, 7); break;
                case "3": StartGame(200, 5); break;
            }

            Console.WriteLine($"\nИгра окончена! Ваш счет: {score}");
        }
    }
    static void StartGame(int max, int maxAttempts)
    {
        Random rnd = new Random();
        int secret = rnd.Next(1, max + 1);
        attempts = 0;

        Console.WriteLine($"\nЯ загадал число от 1 до {max}. У вас {maxAttempts} попыток!");

        while (attempts < maxAttempts)
        {
            attempts++;
            Console.Write($"Попытка {attempts}/{maxAttempts}: ");

            if (!int.TryParse(Console.ReadLine(), out int guess))
            {
                Console.WriteLine("Введите число!");
                attempts--;
                continue;
            }

            if (guess == secret)
            {
                int points = (maxAttempts - attempts) * 10;
                score += points;
                Console.WriteLine($"Правильно! Вы заработали {points} очков!");
                return;
            }

            Console.WriteLine(guess < secret ? "Больше!" : "Меньше!");
        }

        Console.WriteLine($"Поражение! Загаданное число {secret}");
    }
}
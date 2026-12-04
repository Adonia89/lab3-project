using System;
using System.Diagnostics;
using System.Runtime.InteropServices.Swift;
using System.Text;

class Program
{
    const int MAX_DISPLAY_LEN = 10;
    const int ITERATE_TIMES = 100;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool exitProgram = false;

        while (!exitProgram)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"    
            _ _       
  /\  /\___| | | ___  
 / /_/ / _ \ | |/ _ \ 
/ __  /  __/ | | (_) |
\/ /_/ \___|_|_|\___/ 
                      
");
            Console.ResetColor();

            string[] menuItems = { "1. Отгадай ответ", "2. Об авторе", "3. Сортировка массива","4. Игра крестики-нолики", "5. Выход" };
            int choice = 0;

            while (true)
            {
                for (int i = 0; i < menuItems.Length; i++)
                {
                    if (i == choice)
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("->" + menuItems[i] + " ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine(" " + menuItems[i] + " ");
                    }
                }
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.UpArrow)
                {
                    choice--;
                    if (choice < 0) choice = menuItems.Length - 1;
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    choice++;
                    if (choice >= menuItems.Length) choice = 0;
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    break;
                }

                int currentLineCursor = Console.CursorTop;
                Console.SetCursorPosition(0, currentLineCursor - menuItems.Length);
            }

            Console.Clear();

            // Вызовы методов
            switch (choice)
            {
                case 0:
                    PlayGuessGame();
                    break;
                case 1:
                    ShowInfo();
                    break;
                case 2:
                    SortArrayMenu();
                    break;
                case 3:
                    TicTocToe();
                    break;
                case 4:
                    exitProgram = ConfirmExit();
                    break;
            }
        }

        Console.WriteLine("Программа завершена. Все-го хо-ро-ше-го.");
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        double value = 0;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out value))
            {
                if (value < min || value > max)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: значение должно быть от {min} до {max}. Повторите ввод.");
                    Console.ResetColor();
                }
                else
                {
                    isValid = true;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: введите корректное число.");
                Console.ResetColor();
            }
        }
        return value;
    }

    static int ReadInt(string prompt, int min, int max)
    {
        int value = 0;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value))
            {
                if (value < min || value > max)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: значение должно быть от {min} до {max}. Повторите ввод.");
                    Console.ResetColor();
                }
                else
                {
                    isValid = true;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: введите целое число.");
                Console.ResetColor();
            }
        }
        return value;
    }

    static bool ConfirmExit()
    {
        bool confirmed = false;
        bool exitConfirmed = false;

        while (!exitConfirmed)
        {
            Console.Write("Вы уверены, что хотите выйти? (д/н): ");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "д" || input == "y")
            {
                confirmed = true;
                exitConfirmed = true;
            }
            else if (input == "н" || input == "n")
            {
                confirmed = false;
                exitConfirmed = true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: введите 'д' для выхода или 'н' для отмены.");
                Console.ResetColor();
            }
        }
        return confirmed;
    }

    static void ShowInfo()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(@"    
    /\_____/\
   /  o   o  \
  ( ==  ^  == )
   )         (
  (           )
 ( (  )   (  ) )
(__(__)___(__)__)
");
        Console.ResetColor();
        Console.WriteLine("\n===Информация об авторе===");
        Console.WriteLine("ФИО: Сергеева Елизавета Андреевна");
        Console.WriteLine("Группа:  6101-090301D");
        Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
        Console.ReadKey();
    }

    static void PlayGuessGame()
    {
        Console.WriteLine("\n=== Отгадай ответ ===");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Формула: f = sin²( log₅(b) / √cos(2a) )");
        Console.ResetColor();

        double a = 0;
        bool validA = false;
        while (!validA)
        {
            a = ReadDouble("Введите значение a: ", -10, 10);

            double cos2a = Math.Cos(2 * a);
            if (cos2a < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: cos(2a) < 0 — корень из отрицательного числа невозможен.");
                Console.ResetColor();
            }
            else if (cos2a == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: cos(2a) = 0 — деление на ноль невозможно.");
                Console.ResetColor();
            }
            else
            {
                validA = true;
            }
        }

        double b = 0;
        bool validB = false;
        while (!validB)
        {
            b = ReadDouble("Введите значение b: ", 0.1, 1000);
            if (b <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: b должно быть больше 0");
                Console.ResetColor();
            }
            else
            {
                validB = true;
            }
        }

        double result = CalculateFunction(a, b);
        Console.WriteLine($"Вычисление завершено. Теперь попробуйте угадать ответ!");
        
        GuessTheAnswer(result);

        Console.WriteLine("\nНажмите любую кнопку для возврата в меню...");
        Console.ReadKey();
    }

    static double CalculateFunction(double a, double b)
    {
        double fraction = Math.Log(b, 5) / Math.Sqrt(Math.Cos(2 * a));
        double result = Math.Pow(Math.Sin(fraction), 2);
        return result;
    }

    static void GuessTheAnswer(double correctAnswer)
    {
        int attempts = 3;
        bool guessedCorrectly = false;

        while (attempts > 0 && !guessedCorrectly)
        {
            double userAnswer = ReadDouble($"Введите ваш ответ (попыток осталось: {attempts}): ", -100, 100);

            double roundedResult = Math.Round(correctAnswer, 2);
            double roundedUserAnswer = Math.Round(userAnswer, 2);

            if (Math.Abs(roundedUserAnswer - roundedResult) < 0.001)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Поздравляем! Ответ верный!");
                Console.ResetColor();
                guessedCorrectly = true;
            }
            else
            {
                attempts--;
                if (attempts > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Ответ неверный. Попробуйте еще раз.");
                    Console.ResetColor();
                }
            }
        }

        if (!guessedCorrectly)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Вы исчерпали все попытки.");
            Console.ResetColor();
            Console.WriteLine($"Правильный ответ: {correctAnswer:F2}");
        }
    }

    static void SortArrayMenu()
    {
        Console.WriteLine("\n=== Сортировка массива ===");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("(Гномья сортировка и Сортировка вставками)");
        Console.ResetColor();

        int n = ReadInt("Введите размер массива: ", 1, 10000);
        
        int[] originalArray = CreateRandomArray(n);
        
        Console.WriteLine("\n--- Исходный массив ---");
        PrintArray(originalArray);

        int[] arrayGnome = ArrayClone(originalArray);
        int[] arrayInsertion = ArrayClone(originalArray);

        double gnomeTime = 0;
        for (int i = 0; i < ITERATE_TIMES; i++)
        {
            int[] temp = ArrayClone(originalArray);
            Stopwatch sw1 = Stopwatch.StartNew(); 
            GnomeSort(temp);
            sw1.Stop();
            gnomeTime += sw1.Elapsed.TotalMilliseconds;
        }
        gnomeTime /= ITERATE_TIMES;
        
        GnomeSort(arrayGnome);
        
        double insertionTime = 0;
        for (int i = 0; i < ITERATE_TIMES; i++)
        {
            int[] temp = ArrayClone(originalArray);
            Stopwatch sw2 = Stopwatch.StartNew();
            InsertionSort(temp);
            sw2.Stop();
            insertionTime += sw2.Elapsed.TotalMilliseconds;
        }
        insertionTime /= ITERATE_TIMES;
        
        InsertionSort(arrayInsertion);

        Console.WriteLine("\n--- Гномья сортировка ---");
        PrintArray(arrayGnome);
        Console.WriteLine($"Время выполнения: {gnomeTime:F3} мс");

        Console.WriteLine("\n--- Сортировка вставками ---");
        PrintArray(arrayInsertion);
        Console.WriteLine($"Время выполнения: {insertionTime:F3} мс");

        Console.WriteLine("\nНажмите любую кнопку для возврата в меню...");
        Console.ReadKey();
    }

    static int[] CreateRandomArray(int length)
    {
        Random rand = new Random();
        int[] arr = new int[length];
        for (int i = 0; i < length; i++)
        {
            arr[i] = rand.Next(1, 100);
        }
        return arr;
    }

    static int[] ArrayClone(int[] arr)
    {
        int[] newArr = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            newArr[i] = arr[i];
        }
        return newArr;
    }

    static void PrintArray(int[] arr)
    {
        if (arr.Length > MAX_DISPLAY_LEN)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            Console.ResetColor();
            return;
        }

        foreach (int item in arr)
        {
            Console.Write(item + "\t");
        }
        Console.WriteLine();
    }

    static void GnomeSort(int[] arr)
    {
        int i = 0;
        while (i < arr.Length)
        {
            if (i == 0 || arr[i - 1] <= arr[i])
            {
                i++;
            }
            else
            {
                int temp = arr[i];
                arr[i] = arr[i - 1];
                arr[i - 1] = temp;
                i--;
            }
        }
    }

    static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int current = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > current)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = current;
        }
    }

    static void TicTocToe()
    {
        int size = 10;                          
        char[,] board = new char[size, size];
        bool isXTurn = true;                    
        bool gameOver = false;
        int movesCount = 0;                     

        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                board[i, j] = '.';

        while (!gameOver && movesCount < size * size)
        {
            Console.Clear();
            Console.WriteLine("=== Крестики-нолики (10x10) ===");
            Console.WriteLine("Цель: собрать линию из 5 символов (X или O).");
            Console.WriteLine($"Ход игрока: {(isXTurn ? "X" : "O")}\n");

            PrintTicTacToeBoard(board);

            Console.Write("Введите координаты (строка и столбец от 1 до 10 через пробел): ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');

            int row, col;
            if (parts.Length != 2 || !int.TryParse(parts[0], out row) || !int.TryParse(parts[1], out col))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: введите два числа через пробел!");
                Console.ResetColor();
                Console.ReadKey();
                continue;
            }

            row--;
            col--;

            if (row < 0 || row >= size || col < 0 || col >= size)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: координаты должны быть от 1 до 10!");
                Console.ResetColor();
                Console.ReadKey();
                continue;
            }

            if (board[row, col] != '.')
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: эта клетка уже занята!");
                Console.ResetColor();
                Console.ReadKey();
                continue;
            }

            board[row, col] = isXTurn ? 'X' : 'O';
            movesCount++;

            if (CheckWin(board, row, col, board[row, col], size))
            {
                Console.Clear();
                PrintTicTacToeBoard(board);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nПоздравляем! Игрок {(isXTurn ? "X" : "O")} победил!");
                Console.ResetColor();
                gameOver = true;
            }
            else
            {
                isXTurn = !isXTurn;
            }
        }

        if (!gameOver)
        {
            Console.Clear();
            PrintTicTacToeBoard(board);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nНичья! Поле заполнено, но линия не собрана.");
            Console.ResetColor();
        }

        Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
        Console.ReadKey();
    }

     static void PrintTicTacToeBoard(char[,] board)
    {
        int size = board.GetLength(0);

        Console.Write("   ");
        for (int i = 1; i <= size; i++)
            Console.Write($"{i,2} ");
        Console.WriteLine();

        for (int i = 0; i < size; i++)
        {
            Console.Write($"{i + 1,2} ");
            for (int j = 0; j < size; j++)
            {
                if (board[i, j] == 'X') Console.ForegroundColor = ConsoleColor.Cyan;
                else if (board[i, j] == 'O') Console.ForegroundColor = ConsoleColor.Magenta;
                else Console.ForegroundColor = ConsoleColor.Gray;

                Console.Write($" {board[i, j]} ");
                Console.ResetColor();
            }
            Console.WriteLine();
        }
    }

    static bool CheckWin(char[,] board, int row, int col, char symbol, int size)
    {
        int[] dRow = { 0, 1, 1, 1 };
        int[] dCol = { 1, 0, 1, -1 };

        for (int d = 0; d < 4; d++)
        {
            int count = 1;

            for (int step = 1; step < 5; step++)
            {
                int newRow = row + dRow[d] * step;
                int newCol = col + dCol[d] * step;

                if (newRow >= 0 && newRow < size && newCol >= 0 && newCol < size && board[newRow, newCol] == symbol)
                    count++;
                else
                    break;
            }

            for (int step = 1; step < 5; step++)
            {
                int newRow = row - dRow[d] * step;
                int newCol = col - dCol[d] * step;

                if (newRow >= 0 && newRow < size && newCol >= 0 && newCol < size && board[newRow, newCol] == symbol)
                    count++;
                else
                    break;
            }

            if (count >= 5) return true;
        }
        return false;
    }
}
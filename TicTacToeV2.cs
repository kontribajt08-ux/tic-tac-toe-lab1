using System;
// Вторая версия: кастомизация и счётчик побед

class TicTacToeV2
{
    static char[,] board = new char[3, 3];
    static char currentPlayer;
    static char sym1, sym2;
    static int score1 = 0, score2 = 0;

    static void Main()
    {
        Console.Write("Символ для первого игрока (по умолчанию X): ");
        string input = Console.ReadLine();
        sym1 = string.IsNullOrEmpty(input) ? 'X' : input[0];
        Console.Write("Символ для второго игрока (по умолчанию O): ");
        input = Console.ReadLine();
        sym2 = string.IsNullOrEmpty(input) ? 'O' : input[0];
        if (sym1 == sym2)
        {
            Console.WriteLine("Символы не должны совпадать. Установлены X и O.");
            sym1 = 'X';
            sym2 = 'O';
        }

        bool playAgain = true;
        while (playAgain)
        {
            InitBoard();
            currentPlayer = sym1;
            bool gameOver = false;
            while (!gameOver)
            {
                PrintBoard();
                Console.Write($"Игрок {currentPlayer}, введите строку и столбец (0-2): ");
                string[] coords = Console.ReadLine().Split();
                if (coords.Length != 2 || !int.TryParse(coords[0], out int row) || !int.TryParse(coords[1], out int col))
                {
                    Console.WriteLine("Ошибка ввода.");
                    continue;
                }
                if (row < 0 || row > 2 || col < 0 || col > 2 || board[row, col] != ' ')
                {
                    Console.WriteLine("Некорректный ход.");
                    continue;
                }
                board[row, col] = currentPlayer;
                if (CheckWin(currentPlayer))
                {
                    PrintBoard();
                    Console.WriteLine($"Игрок {currentPlayer} победил!");
                    if (currentPlayer == sym1) score1++;
                    else score2++;
                    gameOver = true;
                }
                else if (IsBoardFull())
                {
                    PrintBoard();
                    Console.WriteLine("Ничья!");
                    gameOver = true;
                }
                else
                {
                    currentPlayer = (currentPlayer == sym1) ? sym2 : sym1;
                }
            }
            Console.WriteLine($"Счёт: {sym1} - {score1}, {sym2} - {score2}");
            Console.Write("Сыграть ещё? (y/n): ");
            playAgain = Console.ReadLine().ToLower() == "y";
        }
    }

    static void InitBoard()
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                board[i, j] = ' ';
    }

    static void PrintBoard()
    {
        Console.Clear();
        Console.WriteLine($"Счёт: {sym1} {score1} : {score2} {sym2}\n");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($" {board[i, 0]} | {board[i, 1]} | {board[i, 2]} ");
            if (i < 2) Console.WriteLine("---+---+---");
        }
    }

    static bool CheckWin(char p)
    {
        for (int i = 0; i < 3; i++)
            if ((board[i, 0] == p && board[i, 1] == p && board[i, 2] == p) ||
                (board[0, i] == p && board[1, i] == p && board[2, i] == p))
                return true;
        if ((board[0, 0] == p && board[1, 1] == p && board[2, 2] == p) ||
            (board[0, 2] == p && board[1, 1] == p && board[2, 0] == p))
            return true;
        return false;
    }

    static bool IsBoardFull()
    {
        foreach (char c in board)
            if (c == ' ') return false;
        return true;
    }
}
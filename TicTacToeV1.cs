using System;

class TicTacToeV1
{
    static char[,] board = new char[3, 3];
    static char currentPlayer = 'X';

    static void Main()
    {
        InitBoard();
        while (true)
        {
            PrintBoard();
            Console.Write($"Игрок {currentPlayer}, введите строку и столбец (0-2 через пробел): ");
            string[] input = Console.ReadLine().Split();
            if (input.Length != 2 || !int.TryParse(input[0], out int row) || !int.TryParse(input[1], out int col))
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
                break;
            }
            if (IsBoardFull())
            {
                PrintBoard();
                Console.WriteLine("Ничья!");
                break;
            }
            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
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
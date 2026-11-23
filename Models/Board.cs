using System;

public class Board
{
    public int Size { get; }
    private char[,] _grid;
    public int AliveCells { get; private set; } = 0;

    public Board(int size)
    {
        Size = size;
        _grid = new char[size, size];

        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                _grid[r, c] = '~';
            }
        }
    }

    public bool IsInside(int r, int c)
    {
        if (r >= 0 && r < Size && c >= 0 && c < Size)
        {
            return true;
        }
        return false;
    }

    public bool CanPlaceShip(int row, int col, bool isHorizontal)
    {
        int row2;
        int col2;

        if (isHorizontal)
        {
            row2 = row;
            col2 = col + 1;
        }
        else
        {
            row2 = row + 1;
            col2 = col;
        }

        if (!IsInside(row, col) || !IsInside(row2, col2))
        {
            return false;
        }

        for (int r = row - 1; r <= row2 + 1; r++)
        {
            for (int c = col - 1; c <= col2 + 1; c++)
            {
                if (IsInside(r, c) && _grid[r, c] == 'S')
                {
                    return false;
                }
            }
        }

        return true;
    }

    public bool PlaceShip(int row, int col, bool isHorizontal)
    {
        if (!CanPlaceShip(row, col, isHorizontal))
        {
            return false;
        }

        int row2;
        int col2;

        if (isHorizontal)
        {
            row2 = row;
            col2 = col + 1;
        }
        else
        {
            row2 = row + 1;
            col2 = col;
        }

        _grid[row, col] = 'S';
        _grid[row2, col2] = 'S';
        AliveCells += 2;
        return true;
    }

    public void PlaceShipsRandomly(int shipsCount)
    {
        Random rand = new Random();
        int placed = 0;

        while (placed < shipsCount)
        {
            int row = rand.Next(0, Size);
            int col = rand.Next(0, Size);
            bool isHorizontal;
            if (rand.Next(0, 2) == 0)
            {
                isHorizontal = true;
            }
            else
            {
                isHorizontal = false;
            }

            if (PlaceShip(row, col, isHorizontal))
            {
                placed++;
            }
        }
    }

    public bool IsAlreadyShot(int r, int c)
    {
        if (_grid[r, c] == 'X' || _grid[r, c] == '*')
        {
            return true;
        }
        return false;
    }

    public bool Shoot(int r, int c)
    {
        if (_grid[r, c] == 'S')
        {
            _grid[r, c] = 'X';
            AliveCells--;
            return true; 
        }

        if (_grid[r, c] == '~')
        {
            _grid[r, c] = '*';
        }
        return false; 
    }

    public bool TryFindAliveShip(out int foundRow, out int foundCol)
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                if (_grid[r, c] == 'S')
                {
                    foundRow = r;
                    foundCol = c;
                    return true;
                }
            }
        }

        foundRow = -1;
        foundCol = -1;
        return false;
    }

    public void Print(bool hideShips)
    {
        Console.Write("   ");
        for (int c = 0; c < Size; c++)
        {
            Console.Write($"{c} ");
        }
        Console.WriteLine();

        for (int r = 0; r < Size; r++)
        {
            Console.Write($"{r}  ");
            for (int c = 0; c < Size; c++)
            {
                char symbol = _grid[r, c];

                if (hideShips && symbol == 'S')
                {
                    symbol = '~';
                }

                Console.Write($"{symbol} ");
            }
            Console.WriteLine();
        }
    }
}
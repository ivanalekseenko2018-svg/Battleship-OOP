using System;

public abstract class Bot
{
    public string Name { get; }
    protected Random _rand = new Random();

    protected int _lastHitRow = -1;
    protected int _lastHitCol = -1;

    protected Bot(string name)
    {
        Name = name;
    }

    public void MakeMove(Board playerBoard)
    {
        bool hit = true;

        while (hit && playerBoard.AliveCells > 0)
        {
            int targetRow;
            int targetCol;

            if (_lastHitRow != -1 && TryGetNeighborTarget(playerBoard, out targetRow, out targetCol))
            {
                Console.WriteLine($"{Name} tries to finish off your ship at [{targetRow}, {targetCol}]");
            }
            else
            {
                _lastHitRow = -1;
                _lastHitCol = -1;
                ChooseTarget(playerBoard, out targetRow, out targetCol);
            }

            hit = playerBoard.Shoot(targetRow, targetCol);

            if (hit)
            {
                Console.WriteLine($"{Name} hit your ship at [{targetRow}, {targetCol}]! Bot gets an extra shot!");

                if (_lastHitRow == -1)
                {
                    _lastHitRow = targetRow;
                    _lastHitCol = targetCol;
                }
                else
                {
                    Console.WriteLine($"{Name} completely destroyed your 2-deck ship!");
                    _lastHitRow = -1;
                    _lastHitCol = -1;
                }
            }
            else
            {
                Console.WriteLine($"{Name} shot at [{targetRow}, {targetCol}] but missed.");
            }
        }
    }

    protected bool TryGetNeighborTarget(Board board, out int row, out int col)
    {
        // Зміщення для 4 сторін: Вгору (-1, 0), Вниз (+1, 0), Вліво (0, -1), Вправо (0, +1)
        int[] dRow = { -1, 1, 0, 0 };
        int[] dCol = { 0, 0, -1, 1 };

        for (int i = 0; i < 4; i++)
        {
            int nextRow = _lastHitRow + dRow[i]; //1 + (-1) = 0
            int nextCol = _lastHitCol + dCol[i]; //2 + 0 = 2

            if (board.IsInside(nextRow, nextCol) && !board.IsAlreadyShot(nextRow, nextCol))
            {
                row = nextRow;
                col = nextCol;
                return true;
            }
        }

        row = -1;
        col = -1;
        return false;
    }

    protected void GetRandomTarget(Board board, out int row, out int col)
    {
        while (true)
        {
            int r = _rand.Next(0, board.Size);
            int c = _rand.Next(0, board.Size);

            if (!board.IsAlreadyShot(r, c))
            {
                row = r;    
                col = c;
                return;
            }
        }
    }

    protected abstract void ChooseTarget(Board board, out int row, out int col);
}

public class EasyBot : Bot
{
    public EasyBot() : base("Easy Bot") { }

    protected override void ChooseTarget(Board board, out int row, out int col)
    {
        GetRandomTarget(board, out row, out col);
    }
}

public class HardBot : Bot
{
    private int _turnCount = 0;

    public HardBot() : base("Hard Bot") { }

    protected override void ChooseTarget(Board board, out int row, out int col)
    {
        _turnCount++;

        if (_turnCount % 3 == 0)
        {
            if (_rand.Next(0, 2) == 1)
            {
                if (board.TryFindAliveShip(out row, out col))
                {
                    Console.WriteLine("[RADAR] Hard Bot got lucky (50% chance) and detected one of your ship decks");
                    return;
                }
            }
            else
            {
                Console.WriteLine("[RADAR] Hard Bot tried to scan the field, but radar failed (50% chance missed).");
            }
        }

        GetRandomTarget(board, out row, out col);
    }
}
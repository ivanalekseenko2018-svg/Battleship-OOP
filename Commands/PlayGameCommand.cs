using System;

public class PlayGameCommand : ICommand
{
    private IGameService _gameService;
    private IPlayerService _playerService;

    public PlayGameCommand(IGameService gameService, IPlayerService playerService)
    {
        _playerService = playerService;
        _gameService = gameService;
    }

    public string GetInfo()
    {
        return "Play game (Battleship)";
    }

    private void PlacePlayerShips(Board playerBoard, int shipsCount)
    {
        int placeChoice;
        while (true)
    {
    Console.WriteLine("\nHow do you want to place your ships?");
    Console.WriteLine("1. Randomly");
    Console.WriteLine("2. Manually");
    Console.Write("Your choice: ");

    if (int.TryParse(Console.ReadLine(), out placeChoice) && (placeChoice == 1 || placeChoice == 2))
    {
        break;
    }
    Console.WriteLine("Invalid choice. Please enter 1 or 2.");
    }

        if (placeChoice == 1)
        {
            playerBoard.PlaceShipsRandomly(shipsCount);
            Console.WriteLine("Your ships have been placed randomly:");
            playerBoard.Print(false);
            return;
        }

        int placed = 0;
        while (placed < shipsCount)
        {
            Console.WriteLine($"\nYour board (placed {placed}/{shipsCount} two-deck ships):");
            playerBoard.Print(false);

            Console.Write($"Enter row(up-down) (0-{playerBoard.Size - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int row))
            {
                Console.WriteLine("Invalid number. Try again.");
                continue;
            }

            Console.Write($"Enter column(<--->) (0-{playerBoard.Size - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int col))
            {
                Console.WriteLine("Invalid number. Try again.");
                continue;
            }

            Console.Write("Orientation (1 - Horizontal, 2 - Vertical): ");
            if (!int.TryParse(Console.ReadLine(), out int orient) || (orient != 1 && orient != 2))
            {
                Console.WriteLine("Invalid orientation. Enter 1 or 2.");
                continue;
            }

            bool isHorizontal;
            if (orient == 1)
            {
                isHorizontal = true;
            }
            else
            {
                isHorizontal = false;
            }

            if (playerBoard.PlaceShip(row, col, isHorizontal))
            {
                placed++;
                Console.WriteLine("Ship placed!");
            }
            else
            {
                Console.WriteLine("Cannot place ship here! Check board bounds and 1-cell distance from other ships.");
            }
        }
    }

    private void PlayerTurn(Board playerBoard, Board botBoard)
    {
        bool hit = true;

        while (hit && botBoard.AliveCells > 0)
        {
            Console.WriteLine("\n your board:");
            playerBoard.Print(false);

            Console.WriteLine("\n enemy board:");
            botBoard.Print(true);

            Console.WriteLine($"\nYour turn! Enemy ship decks left: {botBoard.AliveCells}");
            Console.Write($"Enter row to shoot(up-down) (0-{botBoard.Size - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int row))
            {
                Console.WriteLine("Invalid row. Try again.");
                continue;
            }

            Console.Write($"Enter column to shoot(<--->) (0-{botBoard.Size - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int col))
            {
                Console.WriteLine("Invalid column. Try again.");
                continue;
            }

            if (!botBoard.IsInside(row, col))
            {
                Console.WriteLine("Out of bounds! Try again.");
                continue;
            }

            if (botBoard.IsAlreadyShot(row, col))
            {
                Console.WriteLine("You already shot there! Choose another cell.");
                continue;
            }

            hit = botBoard.Shoot(row, col);

            if (hit)
            {
                Console.WriteLine("hit! You get an extra shot!");
            }
            else
            {
                Console.WriteLine("miss! Turn passes to the bot.");
            }
        }
    }

    public void Execute()
    {
       var currentUser = _playerService.CurrentUser;
        if (currentUser == null)
        {
            Console.WriteLine("Please login first to play a game!");
            return;
        }

        Console.WriteLine("Choose difficulty:");
        Console.WriteLine("1. Easy Bot (6x6 board, 3 ships, 15 rating)");
        Console.WriteLine("2. Hard Bot (8x8 board, 4 ships, 40 rating, 50% radar every 3 turns)");
        Console.Write("Your choice: ");

        if (!int.TryParse(Console.ReadLine(), out int diffChoice) || (diffChoice != 1 && diffChoice != 2))
        {
            Console.WriteLine("Invalid difficulty choice.");
            return;
        }

        Bot bot;
        Game game;

        if (diffChoice == 1)
        {
            bot = new EasyBot();
            game = GameFactory.GetEasyGame(bot.Name);
        }
        else
        {
            bot = new HardBot();
            game = GameFactory.GetHardGame(bot.Name);
        }

        int boardSize = game.GetBoardSize();
        int shipsCount = game.GetShipsCount();

        Board playerBoard = new Board(boardSize);
        Board botBoard = new Board(boardSize);

        botBoard.PlaceShipsRandomly(shipsCount);
        PlacePlayerShips(playerBoard, shipsCount);

        Console.WriteLine("\n battle starts");

        while (playerBoard.AliveCells > 0 && botBoard.AliveCells > 0)
        {
            PlayerTurn(playerBoard, botBoard);

            if (botBoard.AliveCells > 0)
            {
                Console.WriteLine($"\n{bot.Name}'s turn");
                bot.MakeMove(playerBoard);
            }
        }

        bool isPlayerWin;
        if (playerBoard.AliveCells > 0)
        {
            isPlayerWin = true;
        }
        else
        {
            isPlayerWin = false;
        }

        Console.WriteLine("\n game over");
        Console.WriteLine("Enemy board revealed:");
        botBoard.Print(false);

        if (isPlayerWin)
        {
            Console.WriteLine($"congratulations, {currentUser.UserName}! You defeated {bot.Name}!");
        }
        else
        {
            Console.WriteLine($"defeat! {bot.Name} destroyed all your ships.");
        }

        _gameService.PlayBotGame(currentUser, game, isPlayerWin);
        Console.WriteLine($"Your new rating: {currentUser.CurrentRating}");
    }

    
}
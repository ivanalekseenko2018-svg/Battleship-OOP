using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        DbContext db = new DbContext();
        IGameAccountRepository accountRepo = new GameAccountRepository(db);
        IGameRepository gameRepo = new GameRepository(db);
        IGameService service = new GameService(accountRepo, gameRepo);

        List<ICommand> commands = new List<ICommand>
        {
            new LoginCommand(service),
            new LogoutCommand(service),
            new ShowPlayersCommand(service),
            new AddPlayerCommand(service),
            new ShowPlayerStatsCommand(service),
            new PlayGameCommand(service),
            new ShowAllGamesCommand(service)
        };

        while (true)
        {
            Console.WriteLine("\n Battleship Game Menu:");
            if (service.CurrentUser != null)
            {
                Console.WriteLine($"Logged in as: {service.CurrentUser.UserName} (Rating: {service.CurrentUser.CurrentRating})");
            }
            else
            {
                Console.WriteLine("Logged in as: [Guest - please login to play]");
            }

            for (int i = 0; i < commands.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {commands[i].GetInfo()}");
            }
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            if (choice == 0)
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            if (choice >= 1 && choice <= commands.Count)
            {
                Console.WriteLine();
                commands[choice - 1].Execute();
            }
            else
            {
                Console.WriteLine("Unknown command number. Try again.");
            }
        }
    }
}
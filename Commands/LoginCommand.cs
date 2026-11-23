using System;

public class LoginCommand : ICommand
{
    private IGameService _gameService;

    public LoginCommand(IGameService gameService)
    {
        _gameService = gameService;
    }

    public string GetInfo()
    {
        return "Login";
    }

    public void Execute()
    {
        Console.WriteLine("Enter username:");
        string? username = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Invalid username.");
            return;
        }

        Console.WriteLine("Enter password:");
        string? password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Invalid password.");
            return;
        }

        if (_gameService.Login(username, password))
        {
            Console.WriteLine($"Successfully logged in as {username}!");
        }
        else
        {
            Console.WriteLine("Invalid username or password.");
        }
    }
}
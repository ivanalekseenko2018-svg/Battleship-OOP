using System;
public class LoginCommand : ICommand
{
    private IPlayerService _playerService;

    public LoginCommand(IPlayerService playerService)
    {
        _playerService = playerService;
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

        if (_playerService.Login(username, password))
        {
            Console.WriteLine($"Successfully logged in as {username}!");
        }
        else
        {
            Console.WriteLine("Invalid username or password.");
        }
    }
}
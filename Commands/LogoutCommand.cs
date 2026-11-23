using System;

public class LogoutCommand : ICommand
{
    private IGameService _gameService;

    public LogoutCommand(IGameService gameService)
    {
        _gameService = gameService;
    }

    public string GetInfo()
    {
        return "Logout";
    }

    public void Execute()
    {
        if (_gameService.CurrentUser == null)
        {
            Console.WriteLine("You are not logged in.");
            return;
        }

        Console.WriteLine($"Logged out from {_gameService.CurrentUser.UserName}.");
        _gameService.Logout();
    }
}
using System;

public class LogoutCommand : ICommand
{
    private IPlayerService _playerService;

    public LogoutCommand(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    public string GetInfo()
    {
        return "Logout";
    }

    public void Execute()
    {
        if (_playerService.CurrentUser == null)
        {
            Console.WriteLine("You are not logged in.");
            return;
        }

        Console.WriteLine($"Logged out from {_playerService.CurrentUser.UserName}.");
        _playerService.Logout();
    }
}
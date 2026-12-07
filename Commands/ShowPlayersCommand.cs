public class ShowPlayersCommand : ICommand
{
    private IPlayerService _playerService;
    public ShowPlayersCommand(IPlayerService playerService)
    {
        _playerService = playerService;
    }
    public string GetInfo()
    {
        return "Show all players";
    }
    public void Execute()
    {
        foreach (var account in _playerService.ReadAccounts())
        {
            Console.WriteLine($"Id: {account.Id}, UserName: {account.UserName}, CurrentRating: {account.CurrentRating}, GameCount: {account.GameCount}");
        }
    }
}
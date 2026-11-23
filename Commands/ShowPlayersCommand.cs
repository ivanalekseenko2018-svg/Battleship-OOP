public class ShowPlayersCommand : ICommand
{
    private IGameService _gameService;
    public ShowPlayersCommand(IGameService gameService)
    {
        _gameService = gameService;
    }
    public string GetInfo()
    {
        return "Show all players";
    }
    public void Execute()
    {
        foreach (var account in _gameService.ReadAccounts())
        {
            Console.WriteLine($"Id: {account.Id}, UserName: {account.UserName}, CurrentRating: {account.CurrentRating}, GameCount: {account.GameCount}");
        }
    }
}
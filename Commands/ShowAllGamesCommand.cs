public class ShowAllGamesCommand : ICommand
{
    private IGameService _gameService;
    public ShowAllGamesCommand(IGameService gameService)
    {
        _gameService = gameService;
    }
    public string GetInfo()
    {
        return "Show all games";
    }
    public void Execute()
    {
        foreach (var game in _gameService.ReadGames())
        {
            string result;
            if (game.IsWin)
            {
                result = "Win";
            }
            else
            {
                result = "Lose";
            }
            Console.WriteLine($"Id: {game.Index}, PlayerId: {game.PlayerId}, Opponent: {game.OpponentName}, Result: {result}, Rating: {game.Rating}");
        }
    }
}
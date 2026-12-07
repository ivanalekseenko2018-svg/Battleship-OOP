public class ShowPlayerStatsCommand : ICommand
{
    private IGameService _gameService;
    private IPlayerService _playerService;
    public ShowPlayerStatsCommand(IGameService gameService, IPlayerService playerService)
    {
        _gameService = gameService;
        _playerService = playerService;
    }
    public string GetInfo()
    {
        return "Show player stats";
    }
    public void Execute()
    {
        Console.WriteLine("Enter player ID:");
        if (!int.TryParse(Console.ReadLine(), out int PlayerId))
        {
            Console.WriteLine("Invalid player ID.");
            return;
        }

        var account = _playerService.ReadAccountById(PlayerId);
        if (account != null)
        {
            Console.WriteLine($"Id: {account.Id}, UserName: {account.UserName}, CurrentRating: {account.CurrentRating}, GameCount: {account.GameCount}");
            foreach (var game in _gameService.ReadPlayerGamesByPlayerId(PlayerId))
            {
            string result;
                if(game.IsWin)
                {
                    result = "Win";
                }
                else
                {
                    result = "Lose";
                }
                Console.WriteLine($"Game Id: {game.Index}, Opponent: {game.OpponentName}, Result: {result}, Rating: {game.Rating}");
            }
        }
        else
        {
            Console.WriteLine("Player not found.");
            return;
        }
    }
}
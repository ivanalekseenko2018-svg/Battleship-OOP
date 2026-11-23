using System.Collections.Generic;

public interface IGameService
{
    GameAccount? CurrentUser { get; }
    bool Login(string userName, string password);
    void Logout();

    void CreateAccount(GameAccount account);
    List<GameAccount> ReadAccounts();
    GameAccount? ReadAccountById(int id);
    
    void CreateGame(Game game);
    List<Game> ReadGames();
    List<Game> ReadPlayerGamesByPlayerId(int playerId);
    void PlayBotGame(Game game, bool isPlayerWin);
}
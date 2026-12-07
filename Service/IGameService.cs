using System.Collections.Generic;

public interface IGameService
{
    void CreateGame(Game game);
    List<Game> ReadGames();
    List<Game> ReadPlayerGamesByPlayerId(int playerId);
    void PlayBotGame(GameAccount player, Game game, bool isPlayerWin);
}
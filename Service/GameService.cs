using System;
using System.Collections.Generic;
using System.Linq;

public class GameService : IGameService
{
    private IGameRepository _gameRepo;

    public GameService(IGameRepository gameRepo)
    {
        _gameRepo = gameRepo;
    }

    public void CreateGame(Game game)
    {
        _gameRepo.Create(game);
    }

    public List<Game> ReadGames()
    {
        return _gameRepo.ReadAll();
    }

    public List<Game> ReadPlayerGamesByPlayerId(int playerId)
    {
        return _gameRepo.ReadAll().Where(game => game.PlayerId == playerId).ToList();
    }

    public void PlayBotGame(GameAccount player, Game game, bool isPlayerWin)
    {
        if (player == null)
        {
            throw new InvalidOperationException("Login first");
        }

        if (isPlayerWin)
        {
            player.WinGame(game);
        }
        else
        {
            player.LoseGame(game);
        }

        _gameRepo.Create(game);
    }
}
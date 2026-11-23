using System;
using System.Collections.Generic;
using System.Linq;

public class GameService : IGameService
{
    private IGameAccountRepository _accountRepo;
    private IGameRepository _gameRepo;

    public GameAccount? CurrentUser { get; private set; }

    public GameService(IGameAccountRepository accountRepo, IGameRepository gameRepo)
    {
        _accountRepo = accountRepo;
        _gameRepo = gameRepo;
    }

    public bool Login(string userName, string password)
    {
        var account = _accountRepo.ReadAll().FirstOrDefault(a => a.UserName == userName);
        if (account != null && account.VerifyPassword(password))
        {
            CurrentUser = account;
            return true;
        }
        return false;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public void CreateAccount(GameAccount account)
    {
        _accountRepo.Create(account);
    }

    public List<GameAccount> ReadAccounts()
    {
        return _accountRepo.ReadAll();
    }

    public GameAccount? ReadAccountById(int id)
    {
        return _accountRepo.ReadById(id);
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

    public void PlayBotGame(Game game, bool isPlayerWin)
    {
        if (CurrentUser == null)
        {
            throw new InvalidOperationException("Login first");
        }

        if (isPlayerWin)
        {
            CurrentUser.WinGame(game);
        }
        else
        {
            CurrentUser.LoseGame(game);
        }

        _gameRepo.Create(game);
    }
}
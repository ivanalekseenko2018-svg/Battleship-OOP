public class PlayerService : IPlayerService
{
    private IGameAccountRepository _accountRepo;

    public GameAccount? CurrentUser { get; private set; }

    public PlayerService(IGameAccountRepository accountRepo)
    {
        _accountRepo = accountRepo;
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
}
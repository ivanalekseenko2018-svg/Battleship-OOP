public interface IPlayerService
{
    GameAccount? CurrentUser { get; }
    bool Login(string userName, string password);
    void Logout();

    void CreateAccount(GameAccount account);
    List<GameAccount> ReadAccounts();
    GameAccount? ReadAccountById(int id);
}
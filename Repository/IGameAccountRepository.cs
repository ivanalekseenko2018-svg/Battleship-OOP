public interface IGameAccountRepository
{
    void Create(GameAccount account);

    List<GameAccount> ReadAll();
    GameAccount? ReadById(int id);
    void Update(GameAccount account);
    void Delete(int id);
}
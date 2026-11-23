public interface IGameRepository
{
    void Create(Game games);

    List<Game> ReadAll();
    Game? ReadById(int id);
    void Update(Game games);
    void Delete(int id);
}
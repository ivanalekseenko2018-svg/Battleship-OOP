using System.Collections.Generic;
using System.Linq;

public class GameRepository : IGameRepository
{
    private DbContext _context;
    public GameRepository(DbContext context)
    {
        _context = context;
    }
    public void Create(Game game)
    {
        _context.Games.Add(game);
    }
    public List<Game> ReadAll() // весь список
    {
        return _context.Games;
    }
    public Game? ReadById(int id)
    {
        return _context.Games.FirstOrDefault(Game => Game.Index == id);
    }
    public void Update(Game game)
    {
        var existingGame = ReadById(game.Index);
        if(existingGame != null)
        {
            var index = _context.Games.IndexOf(existingGame);
            _context.Games[index] = game;
        }
    }
    public void Delete(int id)
    {
        var game = ReadById(id);
        if(game != null)
        {
            _context.Games.Remove(game);
        }
    }
}

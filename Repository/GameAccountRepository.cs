using System.Linq;
using System.Collections.Generic;

public class GameAccountRepository : IGameAccountRepository
{
    private DbContext _context;
    public GameAccountRepository(DbContext context)
    {
        _context = context;
    }
    public void Create(GameAccount account)
    {
        _context.Accounts.Add(account);
    }
    public List<GameAccount> ReadAll() // весь список
    {
        return _context.Accounts;
    }
    public GameAccount? ReadById(int id)
    {
        return _context.Accounts.FirstOrDefault(account => account.Id == id);
    }
    public void Update(GameAccount account)
    {
        var existingAccount = ReadById(account.Id);
        if(existingAccount != null)
        {
            var index = _context.Accounts.IndexOf(existingAccount);
            _context.Accounts[index] = account;
        }
    }
    public void Delete(int id)
    {
        var account = ReadById(id);
        if(account != null)
        {
            _context.Accounts.Remove(account);
        }
    }
}
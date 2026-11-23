public class DbContext
{
    public List<GameAccount> Accounts{get; set;}
    public List<Game>Games{get;set;}
    public DbContext()
    {
        Accounts = new List<GameAccount>();
        Games = new List<Game>();
        SeedData();
    }
    private void SeedData()
    {
        Accounts.Add(new GameAccount("Ivan_Standard" , "123456"));
        Accounts.Add(new PremiumAccount("Oleg_Premium", "654321"));
        Accounts.Add(new BonusAccount("Max_Bonus", "987654"));
    }
}
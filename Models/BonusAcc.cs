public class BonusAccount : GameAccount
{
    private int _winStreak = 0;
    public BonusAccount(string userName, string password) : base(userName, password) {}
    public override int CalculateWinPoints(Game game)
    {
        int basePoints = game.CalculateRating();
        _winStreak++;
        if (_winStreak >= 3)
        {
            return basePoints + (_winStreak - 2) * 10; 
        }
        return basePoints;
    }
    public override int CalculateLosePoints(Game game)
    {
        _winStreak = 0;
        return game.CalculateRating();
    }


}
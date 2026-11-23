public class PremiumAccount : GameAccount
{
    public PremiumAccount(string userName, string password) : base(userName, password){}
    public override int CalculateLosePoints(Game game)
    {
        int basePoints = game.CalculateRating();
        return basePoints / 2;
    }
}
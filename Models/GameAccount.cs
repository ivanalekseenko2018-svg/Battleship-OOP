
public class GameAccount
{
    private static int _nextId = 1;
    private string _password;
    public int Id {get; }
    public string UserName { get;}
    public int GameCount {get; private set;}
    public int CurrentRating {get;private set;} = 1000;
    public GameAccount(string userName, string password)
    {
        Id = _nextId++;
        UserName = userName;
        _password = password;
    }
    public bool VerifyPassword(string inputPassword){
        return _password == inputPassword;
    }
    public virtual int CalculateWinPoints(Game game)
    {
        return game.CalculateRating();
    }
    public virtual int CalculateLosePoints(Game game)
    {
        return game.CalculateRating();
    }
    public void WinGame(Game game)
    {
        int points = CalculateWinPoints(game);
        game.RecordResult(Id, points, true);
        CurrentRating += points;
        GameCount++;
    }
   
    public void LoseGame(Game game)
    {
        int points = CalculateLosePoints(game);
        ArgumentOutOfRangeException.ThrowIfNegative(points);

        int ratingLoss;
        if(CurrentRating - points < 1)
        {
            ratingLoss = CurrentRating - 1;
        }
        else
        {
            ratingLoss = points;
        }
        if(ratingLoss < 0)
        {
            ratingLoss = 0;
        }
        CurrentRating -= ratingLoss;
        GameCount++;
        game.RecordResult(Id, ratingLoss, false);
    }
}
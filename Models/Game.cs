public abstract class Game
{
    public int PlayerId { get; private set; }
    private static int _nextId = 1;
    public string OpponentName { get; }
    public int Index { get; }
    public int Rating { get; private set; }
    public bool IsWin { get; private set; }
     protected Game(string opponentName)
    {
        Index = _nextId++;
        OpponentName = opponentName;
    }
     public void RecordResult(int playerId, int rating, bool isWin)
    {
        PlayerId = playerId;
        Rating = rating;
        IsWin = isWin;
        
    }
    public abstract int CalculateRating();
    public abstract int GetBoardSize();
    public abstract int GetShipsCount();
}
public class EasyBotGame : Game
{
    public EasyBotGame(string opponentName) : base(opponentName){}
    public override int CalculateRating()
    {
        return 15;
    }
    public override int GetBoardSize()
    {
        return 6;
    }
    public override int GetShipsCount()
    {
        return 3;
    }
}
public class HardBotGame : Game
{
    public HardBotGame(string opponentName) : base(opponentName){}
    public override int CalculateRating()
    {
        return 40;
    }
    public override int GetBoardSize()
    {
        return 8;
    }
    public override int GetShipsCount()
    {
        return 4;
    }

}
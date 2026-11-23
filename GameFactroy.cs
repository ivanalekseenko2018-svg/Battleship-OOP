public static class GameFactory
{
    public static Game GetEasyGame(string opponentName)
    {        
            return new EasyBotGame(opponentName);
    }
    public static Game GetHardGame(string opponentName)
    {
        return new HardBotGame(opponentName);
    }
}
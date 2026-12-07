public class AddPlayerCommand : ICommand
{
    private IPlayerService _playerService;
    public AddPlayerCommand(IPlayerService playerService)
    {
        _playerService = playerService;
    }
    public string GetInfo()
    {
        return "Add player";
    }
    public void Execute()
    {
        Console.WriteLine("Enter player username:");
        string? name = Console.ReadLine();
        foreach (var account in _playerService.ReadAccounts())
        {
            if (account.UserName == name)
            {
                Console.WriteLine("Username already exists.");
                return;
            }
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid username.");
            return;
        }

        Console.WriteLine("Enter player password:");
        string? password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Invalid password.");
            return;
        }

        Console.WriteLine("Enter account type 1 - Standard, 2 - Premium, 3 - Bonus:");
        if (!int.TryParse(Console.ReadLine(), out int accountType) || accountType < 1 || accountType > 3)
        {
            Console.WriteLine("Invalid account type.");
            return;
        }

        GameAccount newAccount;
        switch (accountType)
        {
            case 1:
                newAccount = new GameAccount(name, password);
                break;
            case 2:
                newAccount = new PremiumAccount(name, password);
                break;
            case 3:
                newAccount = new BonusAccount(name, password);
                break;
            default:
                Console.WriteLine("Invalid account type.");
                return;
        }

        _playerService.CreateAccount(newAccount);
        Console.WriteLine("Player created successfully!");
    }
}
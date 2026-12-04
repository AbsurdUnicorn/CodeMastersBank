namespace CodeMastersBank;

public class Bank
{
    // login attempts
    private const int MaxFailedAttempts = 3;
    private const int LoanMultiplier = 5;
    private const string BaseCurrency = "SEK";

    // all users, including admins and customers / Joel request
    private List<User> users = new List<User>();
    private BankAccountRegistry _accountRegistry; // need to be able to find accounts by account number by searching all customers
    private Menu menu = new Menu();

    // interest rate
    public decimal InterestRate { get; } = 1.5m;

    public Bank()
    {
        _accountRegistry = new BankAccountRegistry();
        users.Add(new Admin("admin", "1234", _accountRegistry, users, InterestRate)); 

        // Testsubject
        users.Add(new Customer("joel", "1111", _accountRegistry, InterestRate)); 
        users.Add(new Customer("pierr", "2222", _accountRegistry, InterestRate));
        users.Add(new Customer("liam", "3333", _accountRegistry, InterestRate));
        users.Add(new Customer("zandra", "4444", _accountRegistry, InterestRate));
    }

    // start and show login menu
    public void Start()
    {
        while (true)
        {
            menu.ShowLogo();

            Console.WriteLine("Användarnamn (lämna tomt för att avsluta):");
            string username = menu.ReadChoice();
            if (username == "")
            {
                return;
            }

            Console.WriteLine("Pinkod:");
            string pincode = menu.ReadChoice();

            User? user = Login(username, pincode);
            menu.Pause();

            if (user != null)
            {
                RunSession(user);
                menu.Pause();
            }
        }
    }

    // kontrolll login.
    public User? Login(string username, string pincode)
    {
        User? user = FindUser(username);

        if (user == null)
        {
            menu.ShowMessage("Fel användarnamn eller pinkod.", ConsoleColor.Red);
            return null;
        }

        if (user.IsLocked) // Error user class
        {
            menu.ShowMessage("Kontot är låst.", ConsoleColor.Red);
            return null;
        }

        if (!ValidateCredentials(username, pincode))
        {
            RegisterFailedLogin(user);
            return null;
        }

        user.FailedAttempts = 0; // error user class
        menu.ShowMessage($"Välkommen {user.Username}!", ConsoleColor.Green);
        return user;
    }

    // Sant om användarnamnet finns och pinkoden stämmer
    public bool ValidateCredentials(string username, string pincode)
    {
        User? user = FindUser(username); return user != null && user.CheckPincode(pincode);
    }

    // Räknar misslyckade försök och låser användaren efter tre
    public void RegisterFailedLogin(User user)
    {
        user.FailedAttempts++;

        if (user.FailedAttempts >= MaxFailedAttempts)
        {
            user.IsLocked = true; menu.ShowMessage("För många försök. Kontot är nu låst.", ConsoleColor.Red);
        }
        else
        {
            int left = MaxFailedAttempts - user.FailedAttempts;
            menu.ShowMessage($"Fel användarnamn eller pinkod. Försök kvar: {left}", ConsoleColor.Red);
        }
    }

    // Sant om ingen annan har användarnamnet
    public bool IsUsernameUnique(string username)
    {
        return FindUser(username) == null;
    }

    // Söker bland alla kunders konton
    public BankAccount? FindAccount(string accountNumber)
    {
        return _accountRegistry.UserBankAccounts.FirstOrDefault(account => account.AccountNumber == accountNumber);
    }

    // Summerar kundens saldo i SEK
    // TODO: räkna om andra valutor när ExchangeRate är klar
    public decimal GetTotalBalance(Customer customer)
    {
        return customer.accounts.Where(account => account.Currency.ToUpper() == BaseCurrency).Sum(account => account.Balance);
    }

    // Lånet får vara högst 5 gånger kundens totala saldo
    public bool CanTakeLoan(Customer customer, decimal amount)
    {
        return amount > 0 && amount <= GetTotalBalance(customer) * LoanMultiplier;
    }

    // Hittar en användare, oavsett stora eller små bokstäver
    private User? FindUser(string username)
    {
        return users.FirstOrDefault(user => user.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    // Visar menyn tills användaren loggar ut
    private void RunSession(User user)
    {
        while (true)
        {
            menu.ShowMainMenu(user);
            string choice = menu.ReadChoice();

            if (choice == "0")
            {
                menu.ShowMessage("Du är utloggad.", ConsoleColor.Yellow);
                return;
            }

            if (user is Admin admin)
            {
                HandleAdminChoice(admin, choice);
            }
            else if (user is Customer customer)
            {
                HandleCustomerChoice(customer, choice);
            }

            menu.Pause();
        }
    }

    private void HandleAdminChoice(Admin admin, string choice)
    {
        switch (choice)
        {
            case "1":
                admin.AddCustomer();
                break;
            case "2":
            case "3":
                break;
            default:
                menu.ShowMessage("Ogiltigt val.", ConsoleColor.Red);
                break;

        }
    }

    private void HandleCustomerChoice(Customer customer, string choice)
    {
        switch (choice)
        {
            case "1":
                customer.ViewAccounts();
                break;
            case "4":
                customer.CreateSavingsAccount(); // Error need CreateSavingsAccount method in customer class
                break;
            case "2":
            case "3":
            case "5":
            case "6":
            case "7":
                break;
            default:
                menu.ShowMessage("Ogiltigt val.", ConsoleColor.Red);
                break;
        }
    }

}



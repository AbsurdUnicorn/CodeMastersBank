namespace CodeMastersBank;

public class Bank
{
    
    private const int MaxFailedAttempts = 3;
    private const int LoanMultiplier = 5;
    private const string BaseCurrency = "SEK";
    public static List<User> users = new List<User>();
    private BankAccountRegistry _accountRegistry;
    private Menu menu = new Menu();
    public static ExchangeRate exchangeRate = new ExchangeRate();
    public decimal InterestRate { get; } = 1.5m;

    public Bank()
    {
        // Create the account registry and add an admin user
        _accountRegistry = new BankAccountRegistry(); users.Add(new Admin("admin", "1234", _accountRegistry, users, InterestRate, this, exchangeRate));

        // customer list
        users.Add(new Customer("joel", "1111", _accountRegistry, InterestRate, this));
        users.Add(new Customer("pierre", "2222", _accountRegistry, InterestRate, this));
        users.Add(new Customer("liam", "3333", _accountRegistry, InterestRate, this));
        users.Add(new Customer("zandra", "4444", _accountRegistry, InterestRate, this));
    }

    // Starts the bank 
    public void Start()
    {
        TransferProcessor.Start();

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

    //login checks
    public User? Login(string username, string pincode)
    {
        User? user = FindUser(username);

        if (user == null)
        {
            menu.ShowMessage("Fel användarnamn eller pinkod.", ConsoleColor.Red);
            return null;
        }

        if (user.IsLocked)
        {
            menu.ShowMessage("Kontot är låst.", ConsoleColor.Red);
            return null;
        }

        if (!ValidateCredentials(username, pincode))
        {
            RegisterFailedLogin(user);
            return null;
        }

        user.FailedAttempts = 0;
        menu.ShowMessage($"Välkommen {user.Username}!", ConsoleColor.Green);
        return user;
    }

    // Checks if the username and pincode match a user
    public bool ValidateCredentials(string username, string pincode)
    {
        User? user = FindUser(username); return user != null && user.CheckPincode(pincode);
    }

    // Counts a failed login and locks the account after 3 failed attempts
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

    // True if no user has this username
    public bool IsUsernameUnique(string username)
    {
        return FindUser(username) == null;
    }

    // Finds a bank account by account number
    public BankAccount? FindAccount(int accountNumber)
    {
        return _accountRegistry.UserBankAccounts.FirstOrDefault(account => account.AccountNumber == accountNumber);
    }

    // Calculates the total balance of a customer in SEK, ignoring accounts with unknown currencies
    public decimal GetTotalBalance(Customer customer)
    {
        decimal total = 0;

        foreach (BankAccount account in customer.accounts)
        {
            try
            {
                total += exchangeRate.Convert(account.Balance, account.Currency, BaseCurrency); // Convert to SEK and add to the total
            }
            catch (ArgumentException)
            {
                // Unknown currency: no rate set yet, so this account is not counted
            }
        }

        return total;
    }

    // True if the amount is positive and at most 5 times the total balance
    public bool CanTakeLoan(Customer customer, decimal amount)
    {
        decimal existingLoans = customer.GetTotalLoans();
        decimal ownMoney = GetTotalBalance(customer) - existingLoans;
        return amount > 0 && existingLoans + amount <= ownMoney * LoanMultiplier;
    }

    // Finds a user by username, ignoring lower/upper case
    private User? FindUser(string username)
    {
        return users.FirstOrDefault(user => user.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    // Runs the main menu for the logged-in user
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

    // admin menu
    private void HandleAdminChoice(Admin admin, string choice)
    {
        switch (choice)
        {
            case "1":
                admin.AddCustomer();
                break;
            case "2":
                admin.AddAdmin();
                break;
            case "3":
                admin.DeleteUser();
                break;
            case "4":
                admin.UpdateExchangeRate();
                break;
            case "5":
                admin.ViewAllUsers();
                break;
            case "6":
                admin.FindUser();
                break;
            default:
                menu.ShowMessage("Ogiltigt val.", ConsoleColor.Red);
                break;

        }
    }

    // customer menu
    private void HandleCustomerChoice(Customer customer, string choice)
    {
        switch (choice)
        {
            case "1":
                customer.ShowAccounts();
                break;
            case "2":
                customer.ViewAccount();
                break;
            case "3":
                Console.WriteLine("Valuta (t.ex. SEK):");
                customer.CreateAccount(menu.ReadChoice().ToUpper());
                break;
            case "4":
                customer.CreateSavingsAccount();
                break;
            case "5":
                customer.Transfer();
                break;
            case "6":
                // Ask for the amount here because TakeLoan needs it
                Console.WriteLine("Hur mycket vill du låna?");
                if (decimal.TryParse(menu.ReadChoice(), out decimal amount))
                {
                    customer.TakeLoan(amount);
                }
                else
                {
                    menu.ShowMessage("Du måste ange en siffra.", ConsoleColor.Red);
                }
                break;
            case "7":
                customer.ShowTransactionHistory();
                break;
            case "8":
                customer.Deposit();
                break;
            case "9":
                customer.Withdraw();
                break;
            default:
                menu.ShowMessage("Ogiltigt val.", ConsoleColor.Red);
                break;
        }
    }

}

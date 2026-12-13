using System.Security.Principal;

namespace CodeMastersBank;

public class Customer : User
{
    public List<BankAccount> accounts = new List<BankAccount>();
    List<Loan> loans = new List<Loan>();
    private BankAccountRegistry _bankAccountRegistry;
    private Bank _bank;
    private decimal _interestRate;
    private List<string> _log = new List<string>();
    
    
    public Customer(string username, string pincode, BankAccountRegistry bankAccountRegistry, decimal interestRate, Bank bank)
        :base(username, pincode)
    {
        _bankAccountRegistry = bankAccountRegistry;
        _interestRate = interestRate;
        _bank = bank;
    }
    // Method for opening new bank accounts.
    public void OpenAccount()
    {
        Console.Clear();
        Console.WriteLine("--- Skapa konto ---");

        int choice;
        while (true)
        {
            Console.WriteLine($"Vilken kontotyp vill du skapa?\n1: Bankkonto |2: Sparkonto |0: Avsluta");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ogiltig val! Försök igen.");
            }
            else if(choice < 0 || choice > 2) 
            {
                Console.WriteLine("Ogiltig siffra. Försök igen.");
            }
            else
            {
                break;
            }
        }
        
        switch (choice)
        {
            case 1:
                {
                    Console.Write("Välj valuta för det nya kontot: ");
                    string currency = Console.ReadLine();
                    CreateAccount(currency);
                    break;
                }
            case 2:
                {
                    CreateSavingsAccount();
                    break;
                }
            case 0:
                {
                    return;
                }
            default:
                {
                    Console.WriteLine("Ogiltigt val.");
                    break;
                }
        }
    }
    // Method for creating savings account.
    public void CreateSavingsAccount()
    {
        Console.Clear();
        Console.WriteLine("--- Skapa sparkonto ---");
        decimal balance = 0;

        int accountNumber = _bankAccountRegistry.AccountNumberGenerator();

        Console.Write("Välj namn för sparkontot: ");
        string accountName = Console.ReadLine();

        Console.WriteLine("Välj valuta för kontot: ");
        string currency = Console.ReadLine();
        if (!Bank.exchangeRate.HasRate(currency))
        {
            Console.WriteLine("Okänd valuta.");
            return;
        }
        
        SavingsAccount savingsAccount = new SavingsAccount(accountName, balance, currency, accountNumber, _interestRate);

        RegisterAccount(savingsAccount);
    }
    
    //Method for creating a bank account.
    public void CreateAccount(string currency)
    {
        if (!Bank.exchangeRate.HasRate(currency))
        {
            Console.WriteLine("Okänd valuta.");
            return;
        }
        
        Console.Clear();
        Console.WriteLine("--- Skapa bankkonto ---");
        
        decimal balance = 0;
        
        int accountNumber = _bankAccountRegistry.AccountNumberGenerator();
        
        Console.Write("Välj namn för bankkontot: ");
        string accountName = Console.ReadLine();
        
        BankAccount bankAccount = new BankAccount(accountName, balance, currency, accountNumber);
        RegisterAccount(bankAccount);
    }
    // Method for selecting bank accounts with the help of index.
    public BankAccount SelectAccount()
    {
        Console.Clear();
        ShowAccounts();
        Console.Write("--- Visa konto ---");

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int chosenAccount))
            {
                int correctIndex = chosenAccount - 1;

                if (correctIndex < 0 || correctIndex >= accounts.Count)
                {
                    Console.WriteLine("Det finns ej något konto med det numret");
                }
                else
                {
                    BankAccount bankAccount = accounts[correctIndex];
                    Console.WriteLine(bankAccount);

                    return bankAccount;
                }
            }
            else
            {
                Console.WriteLine("Ogiltig siffra. Försök igen");
            }
        }
    }
    
    // Registers bankaccount to the users bank accounts list containing all users bank accounts.
    private void RegisterAccount(BankAccount account)
    {
        accounts.Add(account);

        _bankAccountRegistry.UserBankAccounts.Add(account);
    }
    
    // Gives the customer the option of withdrawing money from chosen bank account.
    public void Withdraw()
    {
        Console.Clear();
        Console.WriteLine("--- Uttag ---");
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("Det finns tyvärr inga konton att visa.");
            Console.ReadLine();
            return;
        }

        ShowAccounts();
        Console.WriteLine();
        Console.Write("Välj konto för att göra uttag: ");

        BankAccount withdrawAccount = SelectAccount();
        if (withdrawAccount.Balance <= 0)
        {
            Console.WriteLine("Det finns inga pengar på kontot.");
            return;
        }

        Console.Write("Vilket belopp vill du ta ut?: ");

        while (true)
        {
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                bool successfulWithdrawal = withdrawAccount.Withdraw(amount);

                if (!successfulWithdrawal)
                {
                    Console.WriteLine("Ogiltigt belopp");
                }
                else
                {
                    Console.WriteLine($"Lyckat uttag! Du tog ut {amount}{withdrawAccount.Currency}.\n\nDitt nya saldo: {withdrawAccount.Balance}{withdrawAccount.Currency}");
                    Log($"Uttag: {amount} {withdrawAccount.Currency} från {withdrawAccount.Name}");
                    Console.ReadKey();
                    break;
                }
            }
            else
            {
                Console.WriteLine("Du måste ange en siffra.");
            }
        }
    }
    // Gives the customer the option of transferring moneyy between users bank accounts.
    public void Transfer()
    {
        Console.Clear();
        Console.WriteLine("--- Överföring ---");
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("Det finns tyvärr inga konton att visa.");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine();
        Console.Write("Välj konto att överföra från: ");
        BankAccount fromAccount = SelectAccount();
        if (fromAccount.Balance <= 0)
        {
            Console.WriteLine("Det finns inga pengar på kontot.");
            return;
        }

        BankAccount? destinationAccount;
        while (true)
        {
            Console.Write("Kontonummer att överföra till (0 = avbryt): ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Du måste ange en siffra.");
                continue;
            }
            if (number == 0)
            {
                return;
            }

            destinationAccount = _bank.FindAccount(number);

            if (destinationAccount == null)
            {
                Console.WriteLine("Kontot finns inte.");
            }
            else if (destinationAccount == fromAccount)
            {
                Console.WriteLine("Du kan inte överföra till samma konto.");
            }
            else
            {
                break;
            }
        }
        
        while (true)
        {
            Console.Write("Hur mycket vill du överföra?: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                if(amount > fromAccount.Balance)
                {
                    Console.WriteLine("Du kan inte överföra högre belopp än saldot");
                }
                else if(amount <= 0)
                {
                    Console.WriteLine("Du kan inte överföra belopp under 0");
                }
                else
                {
                    bool successfulWithdrawal = fromAccount.Withdraw(amount);

                    if (!successfulWithdrawal)
                    {
                        Console.WriteLine("Ogiltigt belopp");
                    }
                    else
                    {
                        //destinationAccount.Deposit(amount);
                        Console.WriteLine("Överföringen har registrerats och väntar på behandling.");
                        Transfer transfer = new Transfer(fromAccount.AccountNumber, destinationAccount.AccountNumber, amount);
                        TransferProcessor.AddTransfer(transfer);
                        //TransactionHistory.AddTransfer(transfer);
                        Console.ReadKey();
                        break;
                    }
                }
       
            }
            else
            {
                Console.WriteLine("Du måste ange en siffra.");
            }
        }
    }

    // Gives the customer the option of depositing money into the chosen bankaccount.
    public void Deposit()
    {
        Console.Clear();
        Console.WriteLine("--- Insättning ---");
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("Det finns tyvärr inga konton att visa.");
            Console.ReadLine();
            return;
        }

        ShowAccounts();
        Console.WriteLine();
        Console.Write("Välj konto för att göra insättning: ");
        BankAccount depositAccount = SelectAccount();

        Console.Write("Vilket belopp vill du sätta in?: ");

        while (true)
        {
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                if(amount <= 0)
                {
                    Console.WriteLine("För lågt belopp!");
                }
                else
                {
                    depositAccount.Deposit(amount);
                    Log($"Insättning: {amount} {depositAccount.Currency} till {depositAccount.Name}");
                    Console.WriteLine($"Lyckat insättning! Du satte in {amount}{depositAccount.Currency}.\n\nDitt nya saldo: {depositAccount.Balance}{depositAccount.Currency}");
                    if (depositAccount is SavingsAccount savings)
                    {
                        Console.WriteLine($"Ränta: {savings.CalculateInterest(amount)} {savings.Currency} per år.");
                    }
                    Console.ReadKey();
                    break;
                }
            }
            else
            {
                Console.WriteLine("Du måste ange en siffra.");
            }
        }
    }
    
    // This method is used for view details of a chosen bank account.
    public void ViewAccount()
    {
        Console.Clear();
        Console.WriteLine("--- Visa konto ---");

        if (accounts.Count == 0)
        {
            Console.WriteLine("Det finns tyvärr inga konton att visa.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"Välj konto:\n");
        ShowAccounts();

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int chosenAccount))
            {
                int correctIndex = chosenAccount - 1;
                
                if(correctIndex < 0 || correctIndex >= accounts.Count)
                {
                    Console.WriteLine("Det finns ej något konto med det numret");
                }
                else
                {
                    BankAccount bankAccount = accounts[correctIndex];
                    Console.WriteLine(bankAccount);
                    Console.WriteLine();
                    Console.WriteLine("Tryck ENTER för att avsluta.");
                    Console.ReadLine();
                    break;
                }
            }
            else
            {
                Console.WriteLine("Ogiltig siffra. Försök igen");
            }
        }
    }
    // This method makes it possible for the customer to apply for a loan.
    public void TakeLoan(decimal amount)
    {
        Console.Clear();
        Console.WriteLine("--- Ansök om lån ---");

        if (accounts.Count == 0)
        {
            Console.WriteLine("Det finns tyvärr inga konton att visa.");

            return;
        }

        bool loanAccepted = _bank.CanTakeLoan(this, amount);

        if (!loanAccepted)
        {
            Console.WriteLine("Tyvärr, lånet kunde inte beviljas försök igen senare.");
        }
        else
        {
            ShowAccounts();
            BankAccount bankAccount = SelectAccount();

            Loan loan = new Loan(amount);

            decimal loanCost = loan.CalculateInterest();

            Console.WriteLine($"Räntan för lånet kommer kosta {loanCost} SEK per år.");
            Console.WriteLine();
            Console.WriteLine("Vill du fortfarande genomför lånet? |1: \"Ja\"|2: \"Nej\"");

            bool continueLoan = false;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if(choice == 1)
                    {
                        continueLoan = true;
                        break;
                    }
                    else if(choice == 2)
                    {
                        continueLoan = false;
                        break;
                    }
                    else if(choice < 1 || choice > 2)
                    {
                        Console.WriteLine("Du måste ange siffran 1 eller 2");
                    }
                }
                else
                {
                    Console.WriteLine("Du måste ange en siffra.");
                }
            }
            if (!continueLoan)
            {
                Console.WriteLine("Låneprocessen avslutas");

            }
            else
            {
                TransactionHistory transactionHistory = new TransactionHistory();
                loan.PayOut(bankAccount, transactionHistory);
                loans.Add(loan);
                Log($"Lån: {amount} SEK till {bankAccount.Name}");
                Console.WriteLine($"Lånet är nu genomfört och beloppet är överfört till {bankAccount.Name}");
            }

        }
    }
    
    // This method writes out all the bank accounts in a users bank account list.
    public void ShowAccounts()
    {
        int accountNumberCounter = 1;
        
        foreach(BankAccount b in accounts)
        {
            Console.WriteLine($"{accountNumberCounter}:{b.Name} |{b.AccountNumber}| {b.Balance} {b.Currency}");
            accountNumberCounter++;
        }
    }
    
    // This method goes through a transfer list containing various transactions and writes them out in the console.
    public void ShowTransactionHistory()
    {
        foreach (string entry in _log)
        {
            Console.WriteLine(entry);
        }
        
        List<Transfer> transactions = TransactionHistory.GetUserTransfers(UserId);
        int listCounter = 1;

        if (transactions.Count == 0 && _log.Count == 0)
        {
            Console.WriteLine("Det finns inga transaktioner att visa");
            return;
        }
        
        foreach (Transfer transfers in transactions)
        {
            Console.WriteLine($"--- Transaktion {listCounter} ---\nFrån konto: {transfers.FromAccountNum}\nBelopp: {transfers.Amount} {transfers.FromCurrency}\nStatus: {transfers.Status}\nDatum: {transfers.Date}\nTill konto: {transfers.ToAccountNum}");
            listCounter++;
        }
    }
    
    public override string ToString()
    {
        return $"User ID: {UserId}\nAnvändarnamn: {Username}\nRoll: Kund\n";
    }
    
    public decimal GetTotalLoans()
    {
        return loans.Sum(loan => loan.Amount);
    }
    
    private void Log(string text)
    {
        _log.Add($"{DateTime.Now:g} - {text}");
    }
}

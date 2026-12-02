using System.Security.Principal;

namespace CodeMastersBank;

public class Customer : User
{
    public List<BankAccount> accounts = new List<BankAccount>();

    List<Loan> loans = new List<Loan>();

    private BankAccountRegistry _bankAccountRegistry;

    private decimal _interestRate;
    
    public Customer(string username, string pincode, BankAccountRegistry bankAccountRegistry, decimal interestRate)
        :base(username, pincode)
    {
        _bankAccountRegistry = bankAccountRegistry;
        _interestRate = interestRate;
        
    }

    private void OpenAccount()
    {
        Console.WriteLine("Skapa konto: ");

        int choice = 0;
        while (true)
        {
            Console.WriteLine($"Vilken kontotyp vill du skapa?\n 1: SavingsAccount |0: Avsluta");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Ogiltig val! Försök igen.");
            }
            else if(choice != 1 && choice != 0) 
            {
                Console.WriteLine("Ogiltigt alternativ! Försök igen");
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

                        CreateSavingsAccount();



                        break;
                    }
                case 0:
                    {
                        Console.WriteLine("Tryck ENTER för att avsluta.");
                        Console.ReadKey();
                        return;
                    }
                default:
                    {
                        break;
                    }
            }

        
    }
    
    public void CreateSavingsAccount()
    {
        
        decimal balance = 0;

        string accountNumber = _bankAccountRegistry.AccountNumberGenerator();

        Console.Write("Välj namn för sparkontot: ");
        string accountName = Console.ReadLine();

        Console.WriteLine("Välj valuta för kontot: ");
        string currency = Console.ReadLine();

        SavingsAccount savingsAccount = new SavingsAccount(accountName, balance, currency, accountNumber, _interestRate);

        RegisterAccount(savingsAccount);

    }
    public void CreateAccount(string currency)
    {
        decimal balance = 0;

        string accountNumber = _bankAccountRegistry.AccountNumberGenerator();

        Console.Write("Välj namn för bankkontot: ");
        string accountName = Console.ReadLine();



        BankAccount bankAccount = new BankAccount(accountName, balance, currency, accountNumber);

        RegisterAccount(bankAccount);
    }

    public BankAccount SelectAccount()
    {
        Console.Write("Välj konto från listan: ");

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
    private void RegisterAccount(BankAccount account)
    {
        accounts.Add(account);

        _bankAccountRegistry.UserBankAccounts.Add(account);
    }
    public void WithDraw()
    {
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
    public void Transfer()
    {
        ShowAccounts();
    }
    public void Deposit()
    {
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
                    Console.WriteLine($"Lyckat insättning! Du satte in {amount}{depositAccount.Currency}.\n\nDitt nya saldo: {depositAccount.Balance}{depositAccount.Currency}");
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
    public void ViewAccount()
    {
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
    public void ShowAccounts()
    {
        int accountNumberCounter = 1;
        
        foreach(BankAccount b in accounts)
        {
            Console.WriteLine($"{accountNumberCounter}:{b.Name} - {b.Balance}{b.Currency}");
            accountNumberCounter++;
        }
    }
    public override string ToString()
    {
        return $"User ID: {UserId}\nAnvändarnamn: {Username}\nRoll: Kund\n";
    }
}

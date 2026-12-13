namespace CodeMastersBank;

public class BankAccount
{
    public string Name { get; set; }

    // Private setter for Balance to prevent external modification
    public decimal Balance { get; private set; }
    public string Currency { get; set; }
    public int AccountNumber { get; set; }


    // Constructor to initialize a new bank account with the provided details
    public BankAccount(string name, decimal balance, string currency, int accountNumber)
    {
        Name = name;
        Balance = balance;
        Currency = currency;
        AccountNumber = accountNumber;
    }
    
    // Deposit method to add funds to the account
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Balance += amount;
    }
    
    // Withdraw method to remove funds from the account
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
    
    public override string ToString()
    {
        return $"{Name} | {AccountNumber} | {Balance} {Currency}";
    }
}
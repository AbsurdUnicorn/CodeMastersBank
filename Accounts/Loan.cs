namespace CodeMastersBank;

public class Loan
{
    // Private because we don't want to allow external modification of these properties
    public decimal Amount { get; private set; }
    public decimal InterestRate { get; private set; }


    // Constructor for Loan, setting the amount and a default interest rate
    public Loan(decimal amount)
    {
        Amount = amount;
        InterestRate = 6.58m;
    }

    // Constructor for Loan with a chosen interest rate
    public Loan(decimal amount, decimal interestRate)
    {
        Amount = amount;
        InterestRate = interestRate;
    }


    // Calculate interest
    public decimal CalculateInterest()
    {
        return Amount * (InterestRate / 100m);
    }


    // Pay out loan to a bank account and register in transaction history
    public void PayOut(BankAccount account, TransactionHistory history)
    {
        account.Deposit(Bank.exchangeRate.Convert(Amount, "SEK", account.Currency));
    }
}

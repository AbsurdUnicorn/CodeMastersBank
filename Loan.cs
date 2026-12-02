namespace CodeMastersBank;

public class Loan
{    
    // private because we don't want to allow external modification of these properties
    public decimal Amount { get; private set; }
    public decimal InterestRate { get; private set; }



    // Constructor with parameters for amount and interest rate
    public Loan(decimal amount, decimal interestRate)
    {
        Amount = amount;
        InterestRate = interestRate;
    }


    // Calculate interest based on the loan amount and interest rate
    public decimal CalculateInterest()
    {
        return Amount * (InterestRate / 100m);
    }


    // Pay out the loan amount to a bank account and register in transaction history.
    public void PayOut(BankAccount account, TransactionHistory history)
    {
        // Deposit loan amount into account
        account.Deposit(Amount);

       
    }
}
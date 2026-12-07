namespace CodeMastersBank;

public class SavingsAccount : BankAccount
{

    public decimal InterestRate { get; set; }


    // Constructor for SavingsAccount, calling the base constructor of BankAccount
    public SavingsAccount(string name, decimal balance,
                          string currency, int accountNumber,
                          decimal interestRate)
        : base(name, balance, currency, accountNumber)

    // Set the interest rate for the savings account
    {
        InterestRate = interestRate;
    }


    // Calculate interest
    public decimal CalculateInterest(decimal amount)
    {
        if (amount <= 0)
        {
            return 0;
        }

        // Calculate interest based on the amount and interest rate
        decimal interest = amount * (InterestRate / 100m);

        return interest;
    }
}

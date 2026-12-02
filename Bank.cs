namespace CodeMastersBank;

public class Bank
{
    Bank bank = new Bank();
    private List<User> users = new List<User>();
    private BankAccountRegistry _accountRegistry;

    public decimal InterestRate { get; } = 1.5m;

    public Bank()
    {
        _accountRegistry = new BankAccountRegistry();
        users.Add(new Admin("admin1", "12345", _accountRegistry, users, InterestRate, bank));
    }

    public bool CanTakeLoan(Customer customer, decimal amount)
    {
        if(bankAccount.Balance)
    }

}



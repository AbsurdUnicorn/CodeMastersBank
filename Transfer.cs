namespace CodeMastersBank;

public class Transfer
{
    public int FromAccountNum; 
    public int ToAccountNum;
    public decimal Amount;
    public string FromCurrency; 
    public string ToCurrency; 
    public DateTime Date;
    public string Status;

    public Transfer(int fromAccountNum, int toAccountNum, decimal amount)
    {
        FromAccountNum = fromAccountNum;
        ToAccountNum = toAccountNum;
        Amount = amount;
        FromCurrency =  GetCurrency(fromAccountNum);
        ToCurrency = GetCurrency(toAccountNum);
        Date = DateTime.Now;
        Status = "Processing";
    }

    // Get a currency from a bankaccount using its number
    private string GetCurrency(int accountNum)
    {
        // Set starting currency as Sek 
        string currency = "SEK";

        // Check all users for the right account
        foreach (User user in Bank.users)
        {
            if (user is Customer customer)
            {
                foreach (BankAccount bankAccount in customer.accounts)
                {
                    // Get right account and set currency to that accounts currency
                    if (bankAccount.AccountNumber == accountNum)
                    {
                        currency = bankAccount.Currency;
                    }
                }
            }
        }
        
        return currency;
    }
}

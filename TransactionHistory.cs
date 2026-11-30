namespace CodeMastersBank;

public class TransactionHistory
{
    private static List<Transfer> transfers;

    public static void AddTransfer(Transfer transfer)
    {
        transfers.Add(transfer);
    }

    public static void AddEvent(string description)
    {
        
    }

    public static List<Transfer> GetUserTransfers(int userId)
    {
        // Get all accounts connected to the user
        List<BankAccount> accounts = new List<BankAccount>();
        foreach (User user in Bank.users)
        {
            if (user.UserId == userId)
            {
                accounts = user.accounts;
            }
        }

        // Gather all the account numbers of the users account
        List<int> accountNumbers = new List<int>();
        foreach (BankAccount account in accounts)
        {
            accountNumbers.Add(account.AccountNumber);
        }
        
        // Check all transfers made using users accounts and return them in a list
        List<Transfer> userTransfers = new List<Transfer>();
        foreach (Transfer transfer in transfers)
        {
            foreach (int accountNumber in accountNumbers)
            {
                if (transfer.FromAccountNum == accountNumber)
                {
                    userTransfers.Add(transfer);
                }
            }
        }
        
        return userTransfers;
    }
}

namespace CodeMastersBank;

public class TransactionHistory
{
    private static List<Transfer> transfers = new List<Transfer>();

    public static void AddTransfer(Transfer transfer)
    {
        transfers.Add(transfer);
    }

    public static void AddEvent(string description)
    {

    }

    // Gather all transfers related to users accounts and return them as a list
    public static List<Transfer> GetUserTransfers(int userId)
    {
        // Get all accounts connected to the user
        List<BankAccount> accounts = new List<BankAccount>();
        foreach (User user in Bank.users)
        {
            if (user is Customer customer && user.UserId == userId)
            {
                accounts = customer.accounts;
            }
        }

        // Gather all the account numbers of the users account
        List<int> accountNumbers = new List<int>();
        foreach (BankAccount account in accounts)
        {
            accountNumbers.Add(account.AccountNumber);
        }

        //  Check all transfers for ones made from or to users own accounts and return them in a list
        List<Transfer> userTransfers = new List<Transfer>();
        foreach (Transfer transfer in transfers)
        {
            if (accountNumbers.Contains(transfer.FromAccountNum) ||
                accountNumbers.Contains(transfer.ToAccountNum))
            {
                userTransfers.Add(transfer);
            }
        }

        return userTransfers;
    }
}
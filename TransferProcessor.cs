namespace CodeMastersBank;

public class TransferProcessor
{
    private static Queue<Transfer> transfers = new Queue<Transfer>();
    private static Timer timer;

    public static void Start()
    {
        timer = new Timer(_ => ProcessTransfers(), null, TimeSpan.FromMinutes(15), TimeSpan.FromMinutes(15));
    }
    
    public static void AddTransfer(Transfer transfer)
    {
        transfers.Enqueue(transfer);
    }

    public static void ProcessTransfers()
    {
        while (transfers.TryDequeue(out Transfer? transfer))
        {
            BankAccount? fromAccount = FindAccount(transfer.FromAccountNum);
            BankAccount? toAccount = FindAccount(transfer.ToAccountNum);
            
            if (fromAccount == null || toAccount == null)
            {
                transfer.Status = "Failed";
                TransactionHistory.AddTransfer(transfer);
                continue;
            }
            else 
            {
                transfer.Status = "Processing";
            }
        }
    }
    
    // Helper method for finding bank object using account number
    private static BankAccount? FindAccount(int accountNum)
    {
        foreach (User user in Bank.users)
        {
            if (user is Customer customer)
            {
                foreach (BankAccount account in customer.accounts)
                {
                    if (account.AccountNumber == accountNum)
                    {
                        return account;
                    }
                }
            }
        }

        return null; // no account had that number
    }
}

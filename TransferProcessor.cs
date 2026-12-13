namespace CodeMastersBank;

public class TransferProcessor
{
    private static Queue<Transfer> transfers = new Queue<Transfer>();
    private static Timer timer;

    public static void Start()
    {
        if (timer == null)
        {
            timer = new Timer(_ => ProcessTransfers(), null, TimeSpan.FromMinutes(15), TimeSpan.FromMinutes(15));
        }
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

            if (fromAccount == null)
            {
                transfer.Status = "Failed - Could not find Origin account";
                TransactionHistory.AddTransfer(transfer);
            }
            else if (toAccount == null)
            {
                fromAccount.Deposit(transfer.Amount);
                transfer.Status = "Failed - Could not find Receiving account";
                TransactionHistory.AddTransfer(transfer);
            }
            else
            {
                try
                {
                    decimal convertedAmount = Bank.exchangeRate.Convert(transfer.Amount, fromAccount.Currency, toAccount.Currency);

                    toAccount.Deposit(convertedAmount);
                    transfer.Status = "Completed";
                }
                catch (KeyNotFoundException)
                {
                    fromAccount.Deposit(transfer.Amount); // refund the sender
                    transfer.Status = "Failed - No exchange rate for currency";
                }
                TransactionHistory.AddTransfer(transfer);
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

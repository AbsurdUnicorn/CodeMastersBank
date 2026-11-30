using System;
using System.Collections.Generic;
using System.Text;

namespace CodeMastersBank
{
    public class BankAccountRegistry
    {
        public List<BankAccount> UserBankAccounts = new List<BankAccount>();

        public bool AccountNumberControl(string temporaryAccountnumber)
        {
            foreach(BankAccount allBankAccounts in UserBankAccounts)
            {
                if (allBankAccounts.AccountNumber == temporaryAccountnumber)
                {
                    return true;
                }

            }
            return false;
        }
        public string AccountNumberGenerator()
        {
            while (true)
            {
                Random random = new Random();
                int randomAccountNumber = random.Next(100000, 1000000);

                string accountNumber = randomAccountNumber.ToString();

                bool control = AccountNumberControl(accountNumber);

                if (!control)
                {
                    return accountNumber;
                }
            }
            
            

            
        }



    }
    
    

}

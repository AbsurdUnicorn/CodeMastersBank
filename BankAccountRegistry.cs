using System;
using System.Collections.Generic;
using System.Text;

namespace CodeMastersBank
{
    public class BankAccountRegistry
    {
        public List<BankAccount> UserBankAccounts = new List<BankAccount>();

        public bool AccountNumberControl(int temporaryAccountnumber)
        {
            foreach(BankAccount ba in UserBankAccounts)
            {
                if (ba.AccountNumber == temporaryAccountnumber)
                {
                    return true;
                }

            }
            return false;
        }
        public int AccountNumberGenerator()
        {
            Random random = new Random();
            int randomAccountNumber = random.Next(100000, 1000000);
            
            while (true)
            {

                bool control = AccountNumberControl(randomAccountNumber);

                if (!control)
                {
                    return randomAccountNumber;
                }
            }

        }

    }

}

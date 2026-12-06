using System;
using System.Collections.Generic;
using System.Text;

namespace CodeMastersBank
{
    public class BankAccountRegistry
    {
        public List<BankAccount> UserBankAccounts = new List<BankAccount>();

        // AccountNumberControl() Checks if an account number is already taken.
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
        // AccountNumberGenerator() creates a new account number with the help of a random number generator.
        public int AccountNumberGenerator()
        {
            Random random = new Random();

            while (true)
            {

                int randomAccountNumber = random.Next(100000, 1000000);

                bool control = AccountNumberControl(randomAccountNumber);

                if (!control)
                {
                    return randomAccountNumber;
                }
            }

        }

    }

}

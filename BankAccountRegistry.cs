using System;
using System.Collections.Generic;
using System.Text;

namespace CodeMastersBank
{
    internal class BankAccountRegistry
    {
        static private List<BankAccount> UserBankAccounts = new List<BankAccount>();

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



    }
    
    

}

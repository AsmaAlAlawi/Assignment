using Stripe;
using Stripe.FinancialConnections;
using Stripe.V2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class BankAccount
    {
        static int totalAccounts = 0;

        const decimal TOTALACCOUNT = 20000;
 
        public BankAccount(string accountNumber, decimal balance, string owner)
        {
            this.AccountNumber = AccountNumber;
            this.Balance = Balance;
            this.Owner = Owner;
        }

        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Owner { get; set; }



        internal void Deposit(int charge)
        {
            if (charge <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
            Balance += charge;
            Console.WriteLine($"Deposited {charge:C}. New balance: {Balance:C}");
        }

        internal void Withdraw(int charge)
        {
            if (charge <= 0)
            {
               Console.WriteLine("Withdrawal amount must be positive.");
            }
            if (Balance < charge)
            {
                Console.WriteLine("Insufficient funds for withdrawal.");
            }
            Balance -= charge;
            Console.WriteLine($"Withdrew {charge:C}. New balance: {Balance:C}");
        }

        public static void TotalAccounts()
        {
            Console.WriteLine($"Total bank accounts created: {totalAccounts}");
        }
    }
    
}

using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    internal class BankAccountSystem
    {
        static void Main(string[] args)
        {

            /*Description:
Create a class BankAccount with:
- Static field totalAccounts
- AccountNumber, Balance, Owner
Methods:
- Deposit, Withdraw
- Static method ShowTotalAccounts()
Use private fields and public properties with validation (e.g., balance can't be negative).
Create multiple accounts and show total created.*/


            BankAccount account1 = new BankAccount("123456789", "Ali", 900.00m);
            BankAccount account2 = new BankAccount("987654321", "Abdullah", 500m);
            BankAccount account3 = new BankAccount("555666777", "Asma", 2500);


            account1.Deposit(200);
            account1.Withdraw(100);

            account2.Deposit(1500);
            account2.Withdraw(3000);

            account3.Deposit(5000);
            account3.Withdraw(1000);
        }


    }
}

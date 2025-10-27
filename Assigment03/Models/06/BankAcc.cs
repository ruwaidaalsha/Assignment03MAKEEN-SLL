using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._06
{
    public class BankAcc
    {
        private string Owner;
        double balance { get; set; }

        private int accountNumber;

        public BankAcc(string owner, double balance)
        {
            Owner = owner;
            this.balance = balance;
            Console.WriteLine($"-Owner Name{owner}\n-Your Balance:{balance}");


        }

        static int TotalAccount  = 0;
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"{amount} your new Balance: {balance}");
            }
            else
            {
                Console.WriteLine("invalid amount");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"{amount} your new Balnce: {balance}");
            }
            else
            {
                Console.WriteLine("Invalid");
            }
        }


      

       
        public void PrintInfo()
        {
            Console.WriteLine($"Account number: {accountNumber} | The owner: {Owner} | Account Balance: {balance}");
        }

    }
}


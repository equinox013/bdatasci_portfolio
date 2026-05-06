using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingApplication
{
    class Account
    {
        // Declaring variables
        private decimal _balance;
        private String _name;

        // Property
        public String Name
        {
            get { return _name; }
        }

        // Constructor
        public Account(decimal balance, string name)
        {
            this._balance = balance;
            this._name = name;
        }

        // Methods
        public void Deposit(decimal amount)
        {
            this._balance += amount;
            Console.WriteLine($"{amount.ToString("C")} deposited. Your current balance is now {this._balance.ToString("C")}.");
        }

        public void Withdraw(decimal amount)
        {
            this._balance -= amount;
            Console.WriteLine($"{amount.ToString("C")} withdrawn. Your current balance is now {this._balance.ToString("C")}.");
        }

        public void Print()
        {
            Console.WriteLine("\n--- Account Details ---");
            Console.WriteLine("Name Under: " + this._name);
            Console.WriteLine("Balance: " + this._balance.ToString("C"));
            Console.WriteLine("-----------------------\n");
        }
    }
}

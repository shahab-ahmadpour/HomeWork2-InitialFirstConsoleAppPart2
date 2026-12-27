using System;
using System.Text;

namespace HomeWork2.Task2
{
    public class BankAccount
    {
        private decimal balance;

        public decimal Balance
        {
            get { return balance; }
            private set { balance = value; }
        }


        public BankAccount(decimal Amount)
        {
            if(Amount < 0)
            {
                Console.WriteLine("Initial balance cannot be negative.");
            }
            else
            {
                Balance = Amount;
            }
            
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("You must enter an amount greater than zero.");
            }
            else
            {
                Balance += amount;
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("You must enter an amount greater than zero.");
            }
            else if(Balance < amount)
            {
                Console.WriteLine("Not Enough Balance");

            }
            else
            {
                    Balance -= amount;
            }

        }

        public void ShowBalance()
        {
            Console.WriteLine(balance);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2.Task2
{
    public class BankAccount
    {
        private int balance;

        public int Balance
        {
            get { return balance; }
            set { balance = value; }
        }


        public BankAccount(int Amount)
        {
            Balance = Amount;
        }

        public void Deposit(double amount)
        {
            Balance += (int)amount;
        }

        public void Withdraw(double amount)
        {
            if (Balance < amount)
            {
                Console.WriteLine("Not Enough Balance");
            }
            else
            {
                Balance -= (int)amount;
            }

        }

        public void ShowBalance()
        {
            Console.WriteLine(balance);
        }
    }

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        BankAccount bk1 = new BankAccount(1000);

    //        Console.Write("Bardasht : ");
    //        double a = double.Parse(Console.ReadLine());

    //        bk1.Withdraw(a);

    //        bk1.ShowBalance();

    //    }
    //}
}

using HomeWork2.Task1;
using HomeWork2.Task2;
using HomeWork2.Task3;
using HomeWork2.Task4;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2
{
    public class Program
    {
        static void Main(string[] args)
        {
            int choice;
            bool isValid;

            do
            {
                Console.WriteLine("========== C# Exercises Part 2 ==========\n");
                Console.WriteLine("1. Student");
                Console.WriteLine("2. BankAccount");
                Console.WriteLine("3. NumbersAnalyze");
                Console.WriteLine("4. ArrayAnalyzer");
                Console.WriteLine("0. Exit\n");

                Console.Write("Please select an exercise : ");
                isValid = int.TryParse(Console.ReadLine(), out choice);

                if (!isValid)
                {
                    Console.WriteLine("Invalid Choice\n");
                    choice = 5;
                    continue;
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Exercise1\n");
                            RunStudent();
                            break;
                        case 2:
                            Console.WriteLine("Exercise2\n");
                            RunBankAccount();
                            break;
                        case 3:
                            Console.WriteLine("Exercise3\n");
                            RunNumbersAnalyze();
                            break;
                        case 4:
                            Console.WriteLine("Exercise4\n");
                            RunArrayAnalyzer();
                            break;
                        case 0:
                            Console.WriteLine("exit");
                            break;
                        default:
                            Console.WriteLine("Invalid Choice\n");
                            break;
                    }
                }

            }
            while (choice != 0);

        }


        static void RunStudent()
        {

            Student st1 = new Student("Shahab", 30);
            Student st2 = new Student("Ali", 25);

            st1.Introduce();

            st2.Introduce();
        }


        static void RunBankAccount()
        {
            BankAccount bk1 = new BankAccount(1000);

            Console.Write("Bardasht : ");
            decimal a = decimal.Parse(Console.ReadLine());
            Console.Write("Variz : ");
            decimal b = decimal.Parse(Console.ReadLine());



            bk1.Withdraw(a);
            bk1.Deposit(b);
            bk1.ShowBalance();
        }

        static void RunNumbersAnalyze()
        {
            int a = 10;
            int b = 5;
            int c;

            NumbersAnalyze.AnalyzeNumbers(a, ref b, out c);

            Console.Write($"a = {a}");
            Console.WriteLine("");
            Console.Write($"b = {b}");
            Console.WriteLine("");
            Console.Write($"c = {c}\n");
        }

        static void RunArrayAnalyzer()
        {
            Console.WriteLine("Enter Lentgh of Array : ");

            int.TryParse(Console.ReadLine(), out int Length);

            int[] numbers = new int[Length];

            for (int i = 0; i < Length; i++)
            {
                Console.WriteLine("Enter a number : ");
                int AddedNum = int.Parse(Console.ReadLine());
                numbers[i] = AddedNum;
            }

            int max = 0;

            double average = 0;

            ArrayAnalyzer test = new ArrayAnalyzer();

            test.AnalyzeArray(numbers, ref max, out average);

            Console.WriteLine("");
            Console.WriteLine($"Maximum Number : {max}");
            Console.WriteLine($"Avrage of Array : {average}");
        }
    }


}


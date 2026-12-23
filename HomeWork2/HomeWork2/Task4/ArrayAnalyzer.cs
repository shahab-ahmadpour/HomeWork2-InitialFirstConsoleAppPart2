using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2.Task4
{
    public class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] numbers, ref int max, out double average)
        {
            if (numbers.Length == 0)
            {
                max = 0;
                average = 0;
            }
            else
            {
                max = numbers[0];

                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] > max)
                    {
                        max = numbers[i];
                    }
                }


                double sum = 0;
                for (int i = 0; i < numbers.Length; i++)
                {
                    sum += numbers[i];
                }

                average = sum / numbers.Length;
            }

        }

    }

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Console.WriteLine("Enter Lentgh of Array : ");

    //        int Length = int.Parse(Console.ReadLine());

    //        int[] numbers = new int[Length];

    //        for (int i = 0; i < Length; i++)
    //        {
    //            Console.WriteLine("Enter a number : ");
    //            int AddedNum = int.Parse(Console.ReadLine());
    //            numbers[i] = AddedNum;
    //        }

    //        int max = 0;

    //        double average = 0;

    //        ArrayAnalyzer test = new ArrayAnalyzer();

    //        test.AnalyzeArray(numbers, ref max, out average);

    //        Console.WriteLine("");
    //        Console.WriteLine($"Maximum Number : {max}");
    //        Console.WriteLine($"Avrage of Array : {average}");
    //    }
    //}
}

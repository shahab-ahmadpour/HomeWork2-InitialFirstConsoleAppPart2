using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2.Task3
{
    public static class NumbersAnalyze
    {
        public static void AnalyzeNumbers(int a, ref int b, out int c)
        {
            c = a + b;

            b = (int)Math.Pow(b, 2);
        }
    }



    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        int a = 10;
    //        int b = 5;
    //        int c;

    //        NumbersAnalyze.AnalyzeNumbers(a, ref b, out c);

    //        Console.Write($"a = {a}");
    //        Console.WriteLine("");
    //        Console.Write($"b = {b}");
    //        Console.WriteLine("");
    //        Console.Write($"c = {c}");

    //    }
    //}
}

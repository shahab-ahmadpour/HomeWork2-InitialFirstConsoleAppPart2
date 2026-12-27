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

            b = b*b;
        }
    }
}

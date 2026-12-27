using System;
using System.Text;

namespace HomeWork2.Task4
{
    public class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] numbers, ref int max, out double average)
        {
            if(numbers == null)
            {
                Console.WriteLine("Arrays cannot be null");
                max = 0;
                average = 0;
            }
            else if (numbers.Length == 0)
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
}

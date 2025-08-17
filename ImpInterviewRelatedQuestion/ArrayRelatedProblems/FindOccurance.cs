using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpInterviewRelatedQuestion.ArrayRelatedProblems
{
    internal class FindOccurance
    {

        public void FindSecondMax(int[] arr, int n)
        {

            if (n < 2)
            {
                Console.WriteLine("the array must have atleaste 2 number to findout second largest numbers");
                return;
            }

            int max = int.MinValue;
            int max2 = int.MinValue;

            for (int i = 0; i < n; i++)
            {
                if (arr[i] > max)
                {
                    max2 = max;
                    max = arr[i];
                }
                else if (arr[i] > max2 && arr[i] != max)
                {
                    max2 = arr[i];
                }
            }

            if (max2 == int.MinValue)
            {

                Console.WriteLine($"all the values might be same");
                return;
            }
            Console.WriteLine($"Max Vlaue of arry is  {max}");
            Console.WriteLine($"second Max Vlaue of arry is  {max2}");


        }


        public void Findoccurance(int[] arr, int n)
        {
            int[] brr = new int[256];

            for (int i = 0; i < n; i++)
            {
                brr[arr[i]]++;
            }
            for (int i = 0; i < n; i++)
            {
                if (brr[arr[i]] > 0)
                {
                    Console.WriteLine($"The Numer {arr[i]} is occured in this array {brr[arr[i]]} Times");
                    brr[arr[i]] = 0;
                }
            }

        }


        public void FindWithDictionary(int[] arr, int n)
        {

            Dictionary<int, int> res = new Dictionary<int, int>();

            for (int i = 0; i < n; i++)
            {

                if (res.ContainsKey(arr[i]))
                {
                    res[arr[i]]++;
                }
                else
                {
                    res.Add(arr[i], 1);
                }

            }


            for (int i = 0; i < n; i++)
            {
                if (res[arr[i]] > 0)
                {

                    Console.WriteLine($"{arr[i]} occurs {res[arr[i]]}");
                    res[arr[i]] = 0;
                }
            }

            //foreach(var v in res)
            //{
            //    Console.WriteLine(v);
            //}
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpInterviewRelatedQuestion.ArraySortingAlgo
{
    internal class SortingAlgos
    {
        public void BubbleSort(int[]arr,int n)
        {
            Console.WriteLine("Before Sorting");
            foreach (var v in arr)
            {
                Console.Write($"{v} ,");
            }
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                for(int j=i+1;j<n; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        (arr[i], arr[j]) = (arr[j],arr[i]);
                    }
                }
            }
            Console.WriteLine("After Sorting");
            
            foreach (var v in arr)
            {
                Console.Write($"{v} ,");
            }
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}

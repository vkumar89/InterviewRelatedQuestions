using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpInterviewRelatedQuestion.SearchingAlgos
{
    internal class ArraySearch
    {
        public void LinearSearch(int[] arr, int n, int key)
        {
            for (int i = 0; i < n; i++)
            {
                if (arr[i] == key)
                {
                    Console.WriteLine($"The {key} element prensent on {i} Index");
                    return;
                }
            }
        }


        public void BinarySearch(int[] arr, int n, int Key)
        {
            int start = 0;
            int end = n - 1;
            while (start <= end)
            {
                int Mid = (start + end) / 2;
                if (arr[Mid] == Key)
                {
                    Console.WriteLine($"The {Key} element present on {Mid} Index");
                    return;
                }
                else if (arr[Mid] > Key)
                {
                    end = Mid - 1;
                }
                else
                {
                    start= Mid+1;
                }
            }
            Console.WriteLine("Element Not Found");
        }
    }
}

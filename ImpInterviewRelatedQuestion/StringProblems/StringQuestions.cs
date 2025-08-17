using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpInterviewRelatedQuestion.StringProblems
{
    internal class StringQuestions
    {
        public void ReverseString(string str)
        {
            StringBuilder res=new StringBuilder();
            for (int i = str.Length - 1; i >= 0; i--)
            {
                res.Append(str[i]);
            }
            Console.WriteLine($"{res.ToString()}");
        }


        public void palindrome(string str)
        {
            for(int i = 0; i < str.Length / 2; i++)
            {
                if (str[i] != str[(str.Length - 1)-i] )
                {
                    Console.WriteLine($"Given string is not a palindrome ");
                    return;
                }

            }
            Console.WriteLine("palindrome");
        }

        //Find duplicate characters in a string
        public void Duplicates(string str)
        {
            int[] arr = new int[256];
            for(int i=0; i<str.Length; i++)
            {
                
                arr[str[i]]++;
            }
            for(int i=0;i<str.Length; i++)
            {
                if (arr[str[i]] > 1)
                {
                    Console.WriteLine($"{str[i]} =>>  {arr[str[i]]}");
                    arr[str[i]] = 0;
                }
            }
        }


        //Remove duplicates from a string 

        public void RemoveDuplicates(string str)
        {
            string res = "";
            for(int i = 0; i < str.Length; i++)
            {
                if (!res.Contains(str[i]))
                {
                    res += str[i];
                }
            }
            Console.WriteLine(res);
        }

    }
}

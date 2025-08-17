using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpInterviewRelatedQuestion.OtherQuestions
{
    internal class OtherImpQuestions
    {

        public void CreateFibonacci(int num)
        {
            int first = 0, second = 1, next = 0;


            for (int i = 0; i < num; i++)
            {
                Console.WriteLine(first);

                next = first + second;
                first = second;
                second=next;
                
            }
        }



    }
}

using ImpInterviewRelatedQuestion.ArrayRelatedProblems;
using ImpInterviewRelatedQuestion.ArraySortingAlgo;
using ImpInterviewRelatedQuestion.DelegatesExamples;
using ImpInterviewRelatedQuestion.OtherQuestions;
using ImpInterviewRelatedQuestion.SearchingAlgos;
using ImpInterviewRelatedQuestion.StringProblems;
using static ImpInterviewRelatedQuestion.DelegatesExamples.DelegateExamples;

namespace ImpInterviewRelatedQuestion
{




    internal class Program
    {

        static void Main(string[] args)
        {
            int[] arr ={421, 83, 230, 765, 19, 682, 54, 998, 374, 215,
                        607, 332, 846, 101, 67, 599, 475, 12, 384, 723,
                        540, 3, 111, 256, 931, 608, 124, 893, 347, 61,
                        142, 713, 390, 239, 91, 478, 377, 835, 662, 28,
                        109, 649, 953, 278, 579, 198, 424, 155, 808, 469,
                        317, 896, 724, 35, 91, 149, 582, 431, 239, 118,
                        993, 66, 314, 102, 760, 420, 271, 14, 853, 688,
                        572, 354, 229, 721, 193, 810, 278, 549, 690, 186
                          };
            ArraySearch obj = new ArraySearch();

            ArrayProblemsForSearChing de1 = obj.LinearSearch;
            de1 += obj.BinarySearch;
            de1(arr, arr.Length,690);

        }
    }
}

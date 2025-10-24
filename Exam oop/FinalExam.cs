using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class FinalExam : Exam
    {
        //private int totalGrade;
        //private int forQu;
        public FinalExam(int time, int numberQ) : base(time, numberQ)
        {
        }
        public override void showexam()
        {
            int totalGrade = 0;
            int forQu = 0;
            for (int i = 0; i < Questions.Length; i++)
            {
                var q = Questions[i];
                q.theQuestion();

                Console.Write("Your answer (enter id): ");
                 int.TryParse(Console.ReadLine(),out int ansId);

                if (ansId == q.RightAnswer.AnswerId)
                    forQu += q.Mark;

                totalGrade += q.Mark;
                Console.WriteLine();
            }

            Console.WriteLine($"Your Grade: {forQu} / {totalGrade}");
        }


    }   
    
}

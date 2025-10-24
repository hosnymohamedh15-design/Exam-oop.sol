using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberQ) : base(time, numberQ)
        {
        }
        public override  void showexam()
        {


            for (int i = 0; i < Questions.Length; i++)
            {
                var q = Questions[i];
                q.theQuestion();

                Console.Write("Your answer (enter id): ");
                 int.TryParse(Console.ReadLine(),out int ansId);

                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}");
            }

            Console.WriteLine("Exam Finished");
        }
    }
}

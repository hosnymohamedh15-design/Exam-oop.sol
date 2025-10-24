using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class MCQ : Question
    {
        public MCQ(string header, string body, int mark, Answer[] answers): base(header, body, mark)
        {
            Answers = answers;
        }
        public new void theQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class TrueFalse: Question
    {
        public TrueFalse(string header, string body, int mark) : base(header, body, mark)
        {
            Answers =
            [
                new Answer(1, "True"),
                new Answer(2, "False")
            ];

        }

        public new  void theQuestion()
        {
            Console.WriteLine(ToString());

            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberQ { get; set; }
        public Question[] Questions { get; set; }
        public Exam(int time, int numberQ, Question[] questions)
        {
            Time = time;
            NumberQ = numberQ;
            Questions = new Question[numberQ];
        }
        public Exam(int time, int numberQ)
        {
            Time = time;
            NumberQ = numberQ;
            
        }
        public abstract void showexam();
    }
}

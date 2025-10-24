using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        
        public Answer(int AnswerId, string AnswerText)
        {
            this.AnswerId = AnswerId;
            this.AnswerText = AnswerText;
        }
        override public string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }
}

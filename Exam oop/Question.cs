using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal  class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] Answers { get; set; }
        public Answer RightAnswer { get; set; }
        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public object Clone()
        {
           return new Question(Header, Body, Mark);
        }

        public int CompareTo(Question? marks)
        {
            return Mark.CompareTo(marks.Mark);
        }
        public override string ToString()
        {
            return $"Header : {Header} Body : {Body} Mark : {Mark}";
        }
        public void theQuestion()
        {
            Console.WriteLine(ToString());
        }

    }
}

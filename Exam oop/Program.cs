using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace Exam_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    TrueFalse tf = new TrueFalse("Sample Header", "Is the sky blue?", 5);
            //    tf.theQuestion();


        //    MCQ mcq = new MCQ("Sample Header", "What is 2 + 2?", 10, new Answer[]
        //    {
        //            new Answer(1, "3"),
        //            new Answer(2, "4"),
        //            new Answer(3, "5")
        //    });
        //    mcq.theQuestion();
        //}
        Console.Write("Enter Subject ID: ");
            int.TryParse(Console.ReadLine(),out int id);

            Console.Write("Enter Subject Name: ");
            string? name = Console.ReadLine();

            Subject sub = new Subject(id, name);

            sub.CreateExam();
            sub.Exam.showexam();
            sub.ToString();












        }
    }
}

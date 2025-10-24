using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }
        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }
        public void CreateExam()
        {
            Console.WriteLine("Enter Exam Type (final / Practical): ");
            string? type = Console.ReadLine();

            Console.Write("Enter Exam Duration (minutes): ");
             int.TryParse(Console.ReadLine(),out int time);

            Console.Write("Enter Number of Questions: ");
            int.TryParse(Console.ReadLine(), out int num);

            Question[] questions = new Question[num];  

            if (type == "final")
                Exam = new FinalExam(time, num); 
            else if (type == "Practical")
                Exam = new PracticalExam(time, num);
            else 
                           {
                Console.WriteLine("Invalid Exam Type");
                return;
            }
            for (int i = 0; i < num; i++)
                {
                    Console.WriteLine($"Creating Question {i + 1}:");

                    Console.Write("Enter Question Header: ");
                    string? header = Console.ReadLine();

                    Console.Write("Enter Question Body: ");
                    string? body = Console.ReadLine();

                    Console.Write("Enter Question Mark: ");
                    int.TryParse(Console.ReadLine(), out int mark);

                    Console.Write("Enter Question Type (tf / MCQ): ");
                    string? qtype = Console.ReadLine();

                    Question q;

                    if (qtype == "tf")
                    {
                        q = new TrueFalse(header, body, mark);
                        Console.Write("Enter Correct Answer (1 for True, 2 for False): ");
                        int.TryParse(Console.ReadLine(), out int correctId);
                        q.RightAnswer = q.Answers[correctId - 1];
                    }
                    else
                    {
                        Console.Write("Enter number of choices: ");
                        int.TryParse(Console.ReadLine(), out int choiceCount);
                        Answer[] answers = new Answer[choiceCount];

                        for (int j = 0; j < choiceCount; j++)
                        {
                            Console.Write($"Enter choice {j + 1}: ");
                            answers[j] = new Answer(j + 1, Console.ReadLine());
                        }

                        q = new MCQ(header, body, mark, answers);

                        Console.Write("Enter Correct Answer ID: ");
                        int.TryParse(Console.ReadLine(), out int correctId);
                        q.RightAnswer = answers[correctId -1 ];
                    }

                    
                }

            Console.WriteLine("Exam created successfully");
        }

        public override string ToString()
        {
            return $"Subject ID: {SubjectId}, Name: {SubjectName}";
        }

    }
}

using System;
using System.Collections.Generic;

namespace EX_OOP
{
    // Answer Class
    class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText{ get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText =text;
        }

        public override string ToString()
        {
            return $"{AnswerId}.{AnswerText}";
        }
    }

    //-- Base Question 
    abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswersList { get; set; }
        public Answer RightAnswer { get; set; }

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public abstract void ShowQuestion();

        public object Clone() => MemberwiseClone();

        public int CompareTo(Question other)
        {
            return Mark.CompareTo(other.Mark);
        }

        public override string ToString( )
        {
            return $"{Header}\n{Body} (Mark: {Mark})";
        }
    }

    //-- MCQ 
    class MCQQuestion :Question
    {
        public MCQQuestion(string header, string body,int mark) :base(header, body, mark)
        { }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in AnswersList)
                Console.WriteLine(ans);
        }
    }

    // True or False 
    class TrueFalseQuestion :Question
    {
        public TrueFalseQuestion(string header, string body, int mark) :base(header, body, mark)
        {
            AnswersList = new Answer[]
            {
              new Answer(1,"True"),
               new Answer(2,"False")
            };
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in AnswersList)
              Console.WriteLine(ans);
        }
    }

    // Base Exam 
    abstract class Exam
    {
        public int Time { get;set;}
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }

        public Exam(int time, int numQuestions)
        {
            Time = time;
            NumberOfQuestions = numQuestions;
            Questions = new List<Question>();
        }

        public abstract void ShowExam();
    }

    //Final Exam 
    class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions): base(time,  numQuestions ) { }

        public override void ShowExam()
        {
            int totalMarks = 0 ;
            int grade = 0 ;

            Console.WriteLine("\n===== Final Exam =====");
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer ID: ");
                int ansId = int.Parse(Console.ReadLine());
                if (q.RightAnswer != null && ansId == q.RightAnswer.AnswerId)
                    grade += q.Mark;
                totalMarks += q.Mark;
            }

            Console.WriteLine($"\nYour Grade: {grade}/{totalMarks}");
            Console.WriteLine("Exam Completed.");
        }
    }

    //Practical Exam 
    class PracticalExam : Exam
    {
        public PracticalExam(int time, int numQuestions) : base(time, numQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n Practical Exam");
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer ID:");
                int ansId = int.Parse(Console.ReadLine());
                Console.WriteLine($"Right Answer: {q.RightAnswer.AnswerText}\n");
            }

            Console.WriteLine("Exam Completed.");
        }
    }

    // Subject Class
    class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public override string ToString()
        {
            return $"{SubjectId} - {SubjectName}" ;
        }
    }

    //MAIN PROGRAM 
    class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1, "Programming");

            Console.Write("Enter Exam Type (1 for Final, 2 for Practical): ");
            int type = int.Parse(Console.ReadLine());

            Exam exam;
            if (type == 1)
                exam = new FinalExam(60, 2);
            else
                exam = new PracticalExam(30, 2);

            var q1 = new MCQQuestion("Q1","What is the output of 2 + 2?", 5)
            {
                AnswersList = new Answer[]
                {
                    new Answer(1,"3"),
                    new Answer(2,"4"),
                    new Answer(3,"5")
                },
                RightAnswer = new Answer(2,"4")
            };

            var q2 = new TrueFalseQuestion("Q2","C# is an Object-Oriented language?", 5)
            {
                RightAnswer = new Answer(1,"True")
            };
            exam.Questions.Add(q1);
            exam.Questions.Add(q2);
            subject.CreateExam(exam);
            subject.Exam.ShowExam();
        }
    }
}

abstract class Question
{
    public string Level { get; set; }
    public string Body { get; set; }
    public int Mark { get; set; }

    public abstract void ReadQuestion();
    public abstract void DisplayQuestion();
}
class TrueFalseQuestion : Question
{
    public bool Answer { get; set; }

    public override void ReadQuestion()
    {
        Console.Write("Enter Question level: ");
        Level = Console.ReadLine();

        Console.Write("Enter the Question: ");
        Body = Console.ReadLine();

        Console.Write("Question Mark: ");
        Mark = int.Parse(Console.ReadLine());

        Console.Write("Answer (True/False): ");
        Answer = bool.Parse(Console.ReadLine());
    }

    public override void DisplayQuestion()
    {
        Console.WriteLine($"{Body} (True / False)");
    }
}
class ChooseOneQuestion : Question
{
    public string[] Choices = new string[4];
    public int CorrectAnswer { get; set; }

    public override void ReadQuestion()
    {
        Console.Write("Enter Question level: ");
        Level = Console.ReadLine();

        Console.Write("Enter the Question: ");
        Body = Console.ReadLine();

        Console.Write("Question Mark: ");
        Mark = int.Parse(Console.ReadLine());

        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Enter choice number {i + 1}: ");
            Choices[i] = Console.ReadLine();
        }

        Console.Write("Question Answer (1-4): ");
        CorrectAnswer = int.Parse(Console.ReadLine());
    }

    public override void DisplayQuestion()
    {
        Console.WriteLine(Body);
        for (int i = 0; i < 4; i++)
            Console.WriteLine($"{i + 1}) {Choices[i]}");
    }
}
class MultipleChoiceQuestion : Question
{
    public string[] Choices = new string[4];
    public int[] CorrectAnswers;

    public override void ReadQuestion()
    {
        Console.Write("Enter Question level: ");
        Level = Console.ReadLine();

        Console.Write("Enter the Question: ");
        Body = Console.ReadLine();

        Console.Write("Question Mark: ");
        Mark = int.Parse(Console.ReadLine());

        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Enter choice number {i + 1}: ");
            Choices[i] = Console.ReadLine();
        }

        Console.Write("How many correct answers? ");
        int count = int.Parse(Console.ReadLine());

        CorrectAnswers = new int[count];
        for (int i = 0; i < count; i++)
        {
            Console.Write($"Enter correct answer {i + 1}: ");
            CorrectAnswers[i] = int.Parse(Console.ReadLine());
        }
    }

    public override void DisplayQuestion()
    {
        Console.WriteLine(Body);
        for (int i = 0; i < 4; i++)
            Console.WriteLine($"{i + 1}) {Choices[i]}");
    }
}
class Program
{
    static void Main()
    {
        Console.Write("How many questions you want? ");
        int num = int.Parse(Console.ReadLine());

        Question[] questions = new Question[num];

        for (int i = 0; i < num; i++)
        {
            Console.WriteLine("Type of Question you want?");
            Console.WriteLine("1. True or False");
            Console.WriteLine("2. Choose One");
            Console.WriteLine("3. Multiple Choice");
            Console.Write("Choose (1-2-3): ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    questions[i] = new TrueFalseQuestion();
                    break;
                case 2:
                    questions[i] = new ChooseOneQuestion();
                    break;
                case 3:
                    questions[i] = new MultipleChoiceQuestion();
                    break;
            }

            questions[i].ReadQuestion();
            Console.WriteLine("--------------------------------");
        }

        Console.WriteLine("Questions Created Successfully ✅");
    }
}
abstract class Question
{
    public string Text { get; set; }
    public string Level { get; set; }
    public int Mark { get; set; }

    public abstract bool CheckAnswer(string answer);
    public abstract void Display();
}

class TrueFalseQuestion : Question
{
    public bool CorrectAnswer { get; set; }

    public override void Display()
    {
        Console.WriteLine($"Q: {Text}");
        Console.WriteLine("Choose: [True/False]");
    }

    public override bool CheckAnswer(string answer)
    {
        return answer.Equals(CorrectAnswer.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}

class ChooseOneQuestion : Question
{
    public string[] Choices { get; set; }
    public int CorrectChoice { get; set; }

    public override void Display()
    {
        Console.WriteLine($"Q: {Text}");
        for (int i = 0; i < Choices.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {Choices[i]}");
        }
    }

    public override bool CheckAnswer(string answer)
    {
        return int.Parse(answer) == CorrectChoice;
    }
}

class MultipleChoiceQuestion : Question
{
    public string[] Choices { get; set; }
    public string CorrectAnswers { get; set; } // example: "2 4"

    public override void Display()
    {
        Console.WriteLine($"Q: {Text}");
        for (int i = 0; i < Choices.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {Choices[i]}");
        }
    }

    public override bool CheckAnswer(string answer)
    {
        return answer.Trim() == CorrectAnswers.Trim();
    }
}

class Exam
{
    public List<Question> Questions = new List<Question>();
    public int TotalMark = 0;

    public void Start()
    {
        Console.WriteLine("=========== start exam ===========");
        Console.WriteLine("time of the exam: " + DateTime.Now);
        Console.WriteLine("number of question: " + Questions.Count);

        foreach (Question q in Questions)
        {
            Console.WriteLine($"type of question, QLevel: {q.Level}, QMark: {q.Mark}");
            q.Display();
            Console.Write("Your Answer: ");
            string answer = Console.ReadLine();

            if (q.CheckAnswer(answer))
                TotalMark += q.Mark;
        }

        Console.WriteLine("=================================");
        Console.WriteLine("Final Mark = " + TotalMark);
    }
}

class Program
{
    static void Main()
    {
        Exam exam = new Exam();

        // True / False Question
        exam.Questions.Add(new TrueFalseQuestion
        {
            Level = "easy",
            Mark = 1,
            Text = "bla bla bla",
            CorrectAnswer = true
        });

        // Choose One Question
        exam.Questions.Add(new ChooseOneQuestion
        {
            Level = "hard",
            Mark = 2,
            Text = "bla bla bla",
            Choices = new string[] { "bla", "bla", "bla", "bla" },
            CorrectChoice = 2
        });

        // Multiple Choice Question
        exam.Questions.Add(new MultipleChoiceQuestion
        {
            Level = "medium",
            Mark = 3,
            Text = "bla bla bla",
            Choices = new string[] { "bla", "bla", "bla", "bla" },
            CorrectAnswers = "2 4"
        });

        exam.Start();
    }
}

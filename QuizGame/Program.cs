namespace QuizGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] questions = new string[3]
            {
                "1. What is the capital of Italy ?",
                "2. What is the red planet ?",
                "3. What is the largest animal ?"
            };

            string[] answers = new string[3]
            {
                "Rome",
                "Mars",
                "Whale"
            };

            int correctAnswers = 0;

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("-------- Welcome to the Game --------");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Please answer the following question:");
            Console.WriteLine("-------------------------------------");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(questions[i]);
                string userAnswer = Console.ReadLine();

                try
                {
                    bool result = IsTheAnswerCorrect(userAnswer, answers[i]);

                    if (result == true)
                    {
                        Console.WriteLine("Correct Answer!");
                        correctAnswers++;
                    }
                    else
                    {
                        Console.WriteLine($"Sorry, Incorrect Answer, The Correct Answer Is {answers[i]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }

            Console.WriteLine($"Your Score Is {correctAnswers} Of 3");

            Console.WriteLine("Quiz Completed, Thank You For Playing!");
        }

        private static bool IsTheAnswerCorrect(string userInput, string correctAnswer)
        {
            if (string.IsNullOrEmpty(userInput))
            {
                throw new Exception("Answer Cant Be Empty!");
            }
            // The answer is right
            if (userInput == correctAnswer)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

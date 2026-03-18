using MathPracticeApplication.Models;

namespace MathPracticeApplication.Services
{
    public class QuizGenerator
    {
        public Quiz GenerateAdditionQuiz(Customize customize)
        {
            var quiz = new Quiz()
            {
                Customize = customize
            };
            for (int i = 0; i < customize.NumberOfItems; i++)
            {
                int num1, num2;
                if (customize.Difficulty == 1)
                {
                    num1 = Random.Shared.Next(1, 10);
                    num2 = Random.Shared.Next(1, 10);
                }
                else
                {
                    num1 = Random.Shared.Next(10, 100);
                    num2 = Random.Shared.Next(10, 100);
                }

                quiz.Questions.Add(new Question
                {
                    Id = i,
                    Numbers = new List<int> { num1, num2 },
                    Operation = "+",
                    RightAnswer = num1 + num2
                });
            }

            return quiz;
        }

        public Quiz GenerateSubtractionQuiz(Customize customize)
        {
            var quiz = new Quiz() { Customize = customize };
            for (int i = 0; i < customize.NumberOfItems; i++)
            {
                int a, b;
                if (customize.Difficulty == 1)
                {
                    a = Random.Shared.Next(1, 10);
                    b = Random.Shared.Next(1, 10);
                }
                else
                {
                    a = Random.Shared.Next(10, 100);
                    b = Random.Shared.Next(10, 100);
                }

                // ensure non-negative result
                var larger = Math.Max(a, b);
                var smaller = Math.Min(a, b);

                quiz.Questions.Add(new Question
                {
                    Id = i,
                    Numbers = new List<int> { larger, smaller },
                    Operation = "-",
                    RightAnswer = larger - smaller
                });
            }

            return quiz;
        }

        public Quiz GenerateMultiplicationQuiz(Customize customize)
        {
            var quiz = new Quiz() { Customize = customize };
            for (int i = 0; i < customize.NumberOfItems; i++)
            {
                int a, b;
                if (customize.Difficulty == 1)
                {
                    a = Random.Shared.Next(1, 10);
                    b = Random.Shared.Next(1, 10);
                }
                else
                {
                    a = Random.Shared.Next(2, 20);
                    b = Random.Shared.Next(2, 20);
                }

                quiz.Questions.Add(new Question
                {
                    Id = i,
                    Numbers = new List<int> { a, b },
                    Operation = "×",
                    RightAnswer = a * b
                });
            }

            return quiz;
        }

        public Quiz GenerateDivisionQuiz(Customize customize)
        {
            var quiz = new Quiz() { Customize = customize };
            for (int i = 0; i < customize.NumberOfItems; i++)
            {
                int divisor, quotient;
                if (customize.Difficulty == 1)
                {
                    divisor = Random.Shared.Next(1, 10);
                    quotient = Random.Shared.Next(1, 10);
                }
                else
                {
                    divisor = Random.Shared.Next(2, 20);
                    quotient = Random.Shared.Next(2, 20);
                }

                var dividend = divisor * quotient; // ensures integer division

                quiz.Questions.Add(new Question
                {
                    Id = i,
                    Numbers = new List<int> { dividend, divisor },
                    Operation = "÷",
                    RightAnswer = quotient
                });
            }

            return quiz;
        }
    }
}

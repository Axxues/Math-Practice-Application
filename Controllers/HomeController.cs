using MathPracticeApplication.Models;
using MathPracticeApplication.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MathPracticeApplication.Controllers
{
    public class HomeController : Controller
    {

        private readonly QuizGenerator _quizGenerator;

        public HomeController()
        {
            _quizGenerator = new QuizGenerator();
        }

        public IActionResult Index()
        {
            return View(new Customize());
        }

        [HttpPost]
        public IActionResult Quiz(Customize customize)
        {
            if (!ModelState.IsValid)
            {
                return View(customize);
            }

            var quiz = new Quiz();

            switch (customize.Operation)
            {
                case "+":
                    quiz = _quizGenerator.GenerateAdditionQuiz(customize);
                    break;
                case "-":
                    quiz = _quizGenerator.GenerateSubtractionQuiz(customize);
                    break;
                case "×":
                    quiz = _quizGenerator.GenerateMultiplicationQuiz(customize);
                    break;
                case "÷":
                    quiz = _quizGenerator.GenerateDivisionQuiz(customize);
                    break;
                default:
                    ModelState.AddModelError("Operation", "Invalid operation selected.");
                    return View(customize);
            }



            return View(quiz);
        }

        [HttpPost]
        public IActionResult Results(int[] QuestionIds, int[] UserAnswers, int[] RightAnswers, Customize customize)
        {
            if (QuestionIds == null || UserAnswers == null || RightAnswers == null)
            {
                return RedirectToAction("Index");
            }

            var results = new ResultsViewModel();
            results.TotalItems = QuestionIds.Length;
            int score = 0;
            for (int i = 0; i < QuestionIds.Length; i++)
            {
                var correct = RightAnswers[i];
                var user = UserAnswers[i];
                if (user == correct) score++;
            }

            results.Score = score;
            results.Customize = customize;

            return View(results);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

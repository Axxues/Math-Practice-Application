using System.ComponentModel.DataAnnotations;

namespace MathPracticeApplication.Models
{
    public class Quiz
    {
        public Customize Customize { get; set; }

        public List<Question> Questions { get; set; } = new List<Question>();

        public int TotalItems => Questions?.Count ?? 0;
    }
}

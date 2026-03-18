using System.ComponentModel.DataAnnotations;

namespace MathPracticeApplication.Models
{
    public class Question
    {
        public int Id { get; set; }

        public IEnumerable<int> Numbers { get; set; }

        public string Operation { get; set; }

        public int RightAnswer { get; set; }

        [Required]
        public int UserAnswer { get; set; }
    }
}

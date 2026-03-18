using System.ComponentModel.DataAnnotations;

namespace MathPracticeApplication.Models
{
    public class Customize
    {
        [Required]
        public string Operation { get; set; }

        [Required]
        public int Difficulty { get; set; }

        [Required]
        public int NumberOfItems { get; set; }
    }
}

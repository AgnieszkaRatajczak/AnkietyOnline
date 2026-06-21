using System.ComponentModel.DataAnnotations;

namespace AnkietyOnline.Models;

    public class Option
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Text { get; set; } = string.Empty;

        public int SurveyId { get; set; }

        public Survey? Survey { get; set; }

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }




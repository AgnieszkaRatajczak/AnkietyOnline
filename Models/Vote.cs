using System.ComponentModel.DataAnnotations;

namespace AnkietyOnline.Models;

    public class Vote
    {
        public int Id { get; set; }

        public int OptionId { get; set; }

        public Option? Option { get; set; }

        public int SurveyId { get; set; }

        public Survey? Survey { get; set; }

        public string RespondentId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


using System.ComponentModel.DataAnnotations;
namespace AnkietyOnline.ViewModels;

    public class CreateSurveyViewModels
    {
        [Required(ErrorMessage = "Podaj tytuł ankiety.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public List<string> OptionTexts { get; set; } = new() { "", "" };
    }
    public class VoteViewModel
    {
        public int SurveyId { get; set; }

        public string SurveyTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wybierz jedną odpowiedź.")]
        public int? SelectedOptionId { get; set; }

        public List<OptionItemViewModel> Options { get; set; } = new();
    }

    public class OptionItemViewModel
    {
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;
    }

    public class ResultsViewModel
    {
        public int SurveyId { get; set; }

        public string SurveyTitle { get; set; } = string.Empty;

        public List<ResultOptionViewModel> Options { get; set; } = new();

        public int TotalVotes => Options.Sum(o => o.VoteCount);
    }

    public class ResultOptionViewModel
    {
        public string Text { get; set; } = string.Empty;

        public int VoteCount { get; set; }
    }



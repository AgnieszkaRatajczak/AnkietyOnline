using System.ComponentModel.DataAnnotations;
namespace AnkietyOnline.Models;

    public class Survey
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string CreatorId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Option> Options { get; set; } = new List<Option>();
    }


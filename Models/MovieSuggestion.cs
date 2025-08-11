using System.ComponentModel.DataAnnotations;

namespace peliculas.Models
{
    public class MovieSuggestion
    {
        [Required]
        public string? Title { get; set; }
        [Required]
        public string? Category { get; set; }
        [Required]
        public string? Description { get; set; }
    }
}

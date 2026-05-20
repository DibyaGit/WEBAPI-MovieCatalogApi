using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Movie title is required.")]
        [StringLength(200, ErrorMessage = "Movie title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release year is required.")]
        [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Director ID is required.")]
        public int DirectorId { get; set; }

        // Navigation property for the director relation
        public Director? Director { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.DTOs
{
    public class DirectorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class DirectorCreateDto
    {
        [Required(ErrorMessage = "Director name is required.")]
        [StringLength(100, ErrorMessage = "Director name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
    }

    public class DirectorUpdateDto
    {
        [Required(ErrorMessage = "Director name is required.")]
        [StringLength(100, ErrorMessage = "Director name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
    }

    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int DirectorId { get; set; }
        public DirectorDto? Director { get; set; }
    }

    public class MovieCreateDto
    {
        [Required(ErrorMessage = "Movie title is required.")]
        [StringLength(200, ErrorMessage = "Movie title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release year is required.")]
        [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Director ID is required.")]
        public int DirectorId { get; set; }
    }

    public class MovieUpdateDto
    {
        [Required(ErrorMessage = "Movie title is required.")]
        [StringLength(200, ErrorMessage = "Movie title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release year is required.")]
        [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Director ID is required.")]
        public int DirectorId { get; set; }
    }
}

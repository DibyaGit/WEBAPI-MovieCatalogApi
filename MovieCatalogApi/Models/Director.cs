using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.Models
{
    public class Director
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Director name is required.")]
        [StringLength(100, ErrorMessage = "Director name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        // Navigation property for associated movies
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}

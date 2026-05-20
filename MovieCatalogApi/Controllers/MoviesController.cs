using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Data;
using MovieCatalogApi.DTOs;
using MovieCatalogApi.Models;

namespace MovieCatalogApi.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
        {
            var movies = await _context.Movies
                .Include(m => m.Director)
                .ToListAsync();

            var movieDtos = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                DirectorId = m.DirectorId,
                Director = m.Director != null ? new DirectorDto
                {
                    Id = m.Director.Id,
                    Name = m.Director.Name
                } : null
            }).ToList();

            return Ok(movieDtos);
        }

        // GET: api/movies/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Director)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound(new { message = $"Movie with ID {id} not found." });
            }

            var movieDto = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                DirectorId = movie.DirectorId,
                Director = movie.Director != null ? new DirectorDto
                {
                    Id = movie.Director.Id,
                    Name = movie.Director.Name
                } : null
            };

            return Ok(movieDto);
        }

        // POST: api/movies
        [HttpPost]
        public async Task<ActionResult<MovieDto>> CreateMovie([FromBody] MovieCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verify that the director exists
            var director = await _context.Directors.FindAsync(createDto.DirectorId);
            if (director == null)
            {
                return BadRequest(new { message = $"Director with ID {createDto.DirectorId} does not exist." });
            }

            var movie = new Movie
            {
                Title = createDto.Title,
                ReleaseYear = createDto.ReleaseYear,
                DirectorId = createDto.DirectorId
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            // Load the newly created movie with its director details
            var savedMovie = await _context.Movies
                .Include(m => m.Director)
                .FirstAsync(m => m.Id == movie.Id);

            var movieDto = new MovieDto
            {
                Id = savedMovie.Id,
                Title = savedMovie.Title,
                ReleaseYear = savedMovie.ReleaseYear,
                DirectorId = savedMovie.DirectorId,
                Director = savedMovie.Director != null ? new DirectorDto
                {
                    Id = savedMovie.Director.Id,
                    Name = savedMovie.Director.Name
                } : null
            };

            return CreatedAtAction(nameof(GetMovie), new { id = savedMovie.Id }, movieDto);
        }

        // PUT: api/movies/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(int id, [FromBody] MovieUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound(new { message = $"Movie with ID {id} not found." });
            }

            // Verify that the director exists
            var directorExists = await _context.Directors.AnyAsync(d => d.Id == updateDto.DirectorId);
            if (!directorExists)
            {
                return BadRequest(new { message = $"Director with ID {updateDto.DirectorId} does not exist." });
            }

            movie.Title = updateDto.Title;
            movie.ReleaseYear = updateDto.ReleaseYear;
            movie.DirectorId = updateDto.DirectorId;

            _context.Entry(movie).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/movies/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound(new { message = $"Movie with ID {id} not found." });
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

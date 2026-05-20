using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Data;
using MovieCatalogApi.DTOs;
using MovieCatalogApi.Models;

namespace MovieCatalogApi.Controllers
{
    [ApiController]
    [Route("api/directors")]
    public class DirectorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DirectorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/directors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DirectorDto>>> GetDirectors()
        {
            var directors = await _context.Directors.ToListAsync();
            
            var directorDtos = directors.Select(d => new DirectorDto
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();

            return Ok(directorDtos);
        }

        // GET: api/directors/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DirectorDto>> GetDirector(int id)
        {
            var director = await _context.Directors.FindAsync(id);

            if (director == null)
            {
                return NotFound(new { message = $"Director with ID {id} not found." });
            }

            var directorDto = new DirectorDto
            {
                Id = director.Id,
                Name = director.Name
            };

            return Ok(directorDto);
        }

        // POST: api/directors
        [HttpPost]
        public async Task<ActionResult<DirectorDto>> CreateDirector([FromBody] DirectorCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var director = new Director
            {
                Name = createDto.Name
            };

            _context.Directors.Add(director);
            await _context.SaveChangesAsync();

            var directorDto = new DirectorDto
            {
                Id = director.Id,
                Name = director.Name
            };

            return CreatedAtAction(nameof(GetDirector), new { id = director.Id }, directorDto);
        }

        // PUT: api/directors/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDirector(int id, [FromBody] DirectorUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var director = await _context.Directors.FindAsync(id);

            if (director == null)
            {
                return NotFound(new { message = $"Director with ID {id} not found." });
            }

            director.Name = updateDto.Name;

            _context.Entry(director).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/directors/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDirector(int id)
        {
            var director = await _context.Directors.FindAsync(id);

            if (director == null)
            {
                return NotFound(new { message = $"Director with ID {id} not found." });
            }

            _context.Directors.Remove(director);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/directors/{directorId}/movies
        [HttpGet("{directorId}/movies")]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMoviesByDirector(int directorId)
        {
            var directorExists = await _context.Directors.AnyAsync(d => d.Id == directorId);
            if (!directorExists)
            {
                return NotFound(new { message = $"Director with ID {directorId} not found." });
            }

            var movies = await _context.Movies
                .Include(m => m.Director)
                .Where(m => m.DirectorId == directorId)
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
    }
}

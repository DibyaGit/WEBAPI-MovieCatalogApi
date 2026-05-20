using MovieCatalogApi.Models;

namespace MovieCatalogApi.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Ensure the in-memory database is created
            context.Database.EnsureCreated();

            // Check if there is already data seeded
            if (context.Directors.Any())
            {
                return; // DB has been seeded
            }

            // Seed Directors
            var nolan = new Director { Name = "Christopher Nolan" };
            var spielberg = new Director { Name = "Steven Spielberg" };
            var tarantino = new Director { Name = "Quentin Tarantino" };

            context.Directors.AddRange(nolan, spielberg, tarantino);
            context.SaveChanges();

            // Seed Movies
            context.Movies.AddRange(
                new Movie { Title = "Inception", ReleaseYear = 2010, DirectorId = nolan.Id },
                new Movie { Title = "Interstellar", ReleaseYear = 2014, DirectorId = nolan.Id },
                new Movie { Title = "Jurassic Park", ReleaseYear = 1993, DirectorId = spielberg.Id },
                new Movie { Title = "Pulp Fiction", ReleaseYear = 1994, DirectorId = tarantino.Id }
            );
            context.SaveChanges();
        }
    }
}

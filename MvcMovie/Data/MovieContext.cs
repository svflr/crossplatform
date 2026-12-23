using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data;

public class MovieContext : DbContext
{
    public MovieContext(DbContextOptions<MovieContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movie>()
            .Property(movie => movie.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                Id = 1,
                Title = "Back to the Future",
                ReleaseDate = new DateTime(1985, 7, 3),
                Genre = "Science fiction",
                Price = 8.99m
            },
            new Movie
            {
                Id = 2,
                Title = "The Truman Show",
                ReleaseDate = new DateTime(1998, 6, 5),
                Genre = "Drama",
                Price = 7.99m
            },
            new Movie
            {
                Id = 3,
                Title = "Interstellar",
                ReleaseDate = new DateTime(2014, 11, 7),
                Genre = "Science fiction",
                Price = 12.50m
            });
    }
}

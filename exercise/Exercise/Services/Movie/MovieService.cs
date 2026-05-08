namespace Exercise.Services.Movie;

using Data;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.Service;

public sealed class MovieService(CinemaDbContext data) : IMovieService
{
    public async Task<IEnumerable<MovieServiceModel>> GetAllAsync(
        CancellationToken cancellationToken = default)
        => await data.Movies
            .Select(m => new MovieServiceModel(m.Id, m.Title, m.Year, m.Genre, m.IsAvailable))
            .ToListAsync(cancellationToken);

    public async Task<MovieServiceModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
        => await data.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieServiceModel(m.Id, m.Title, m.Year, m.Genre, m.IsAvailable))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<MovieServiceModel> CreateAsync(
        string title,
        int year,
        string genre,
        CancellationToken cancellationToken = default)
    {
        var movie = new MovieDataModel
        {
            Title = title,
            Year = year,
            Genre = genre,
            IsAvailable = true
        };

        data.Movies.Add(movie);
        await data.SaveChangesAsync(cancellationToken);

        return new MovieServiceModel(movie.Id, movie.Title, movie.Year, movie.Genre, movie.IsAvailable);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var movie = await data.Movies.FindAsync([id], cancellationToken);

        if (movie is null)
        {
            return false;
        }

        data.Movies.Remove(movie);
        await data.SaveChangesAsync(cancellationToken);

        return true;
    }
}

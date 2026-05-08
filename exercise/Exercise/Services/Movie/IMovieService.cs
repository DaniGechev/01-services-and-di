namespace Exercise.Services.Movie;

using Models.Service;

public interface IMovieService
{
    Task<IEnumerable<MovieServiceModel>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<MovieServiceModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<MovieServiceModel> CreateAsync(
        string title,
        int year,
        string genre,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

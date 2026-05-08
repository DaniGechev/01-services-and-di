namespace Exercise.Controllers;

using Microsoft.AspNetCore.Mvc;
using Models.Service;
using Models.Web;
using Services.Movie;

[ApiController]
[Route("api/[controller]")]
public sealed class MoviesController(IMovieService movieService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieServiceModel>>> GetAll(
        CancellationToken cancellationToken = default)
    {
        var movies = await movieService.GetAllAsync(cancellationToken);
        return Ok(movies);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieServiceModel>> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieService.GetByIdAsync(id, cancellationToken);

        if (movie is null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    [HttpPost]
    public async Task<ActionResult<MovieServiceModel>> Create(
        CreateMovieRequestModel requestModel,
        CancellationToken cancellationToken = default)
    {
        var movie = await movieService.CreateAsync(
            requestModel.Title,
            requestModel.Year,
            requestModel.Genre,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await movieService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}

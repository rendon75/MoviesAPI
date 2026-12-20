using System;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using MoviesAPI.DTOs;
using MoviesAPI.Entities;
using MoviesAPI.Services;
using MoviesAPI.Utilities;

namespace MoviesAPI.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly IOutputCacheStore outputCacheStore;
    private readonly IFileStorage fileStorage;
    private const string cacheTag = "movies";
    private readonly string container = "movies";

    public MoviesController(ApplicationDbContext context, IMapper mapper, 
        IOutputCacheStore outputCacheStore, IFileStorage fileStorage)
    {
        this.context = context;
        this.mapper = mapper;
        this.outputCacheStore = outputCacheStore;
        this.fileStorage = fileStorage;
    }

    [HttpGet("landing")]
    [OutputCache(Tags = [cacheTag])]
    public async Task<ActionResult<LandingDTO>> Get()
    {
        var today = DateTime.Today;
        var top = 6;
        
        var inTheaters = await context.Movies
            .Where(x => x.MoviesTheaters.Select(mt => mt.MovieId).Contains(x.Id))
            .OrderBy(m => m.ReleaseDate)
            .Take(top)
            .ProjectTo<MovieDTO>(mapper.ConfigurationProvider)
            .ToListAsync();

        var upcomingReleases = await context.Movies
            .Where(x => x.ReleaseDate > today)
            .OrderBy(x => x.ReleaseDate)
            .Take(top)
            .ProjectTo<MovieDTO>(mapper.ConfigurationProvider)
            .ToListAsync();

        var response = new LandingDTO
        {
            InTheaters = inTheaters,
            UpcomingReleases = upcomingReleases
        };

        return response;
    }

    [HttpGet("{id:int}", Name = "GetMovieById")]
    [OutputCache(Tags = [cacheTag])]
    public async Task<ActionResult<MovieDetailsDTO>> Get(int id)
    {
        var movie = await context.Movies
            .ProjectTo<MovieDetailsDTO>(mapper.ConfigurationProvider)
            /* .Include(x => x.MoviesGenres).ThenInclude(x => x.Genre)
            .Include(x => x.MoviesTheaters).ThenInclude(x => x.MovieTheater)
            .Include(x => x.MoviesActors).ThenInclude(x => x.Actor) */
            .FirstOrDefaultAsync(x => x.Id == id);

        

        if (movie is null)
        {
            return NotFound();
        }

        return movie;
    }

    [HttpGet("filter")]
    public async Task<ActionResult<List<MovieDTO>>> Filter([FromQuery] MoviesFilterDTO moviesFilterDTO)
    {
        var moviesQueryable = context.Movies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(moviesFilterDTO.Title))
        {
            moviesQueryable = moviesQueryable.Where(x => x.Title.Contains(moviesFilterDTO.Title));
        }

        if (moviesFilterDTO.InTheaters)
        {
            moviesQueryable = moviesQueryable.Where(x => x.MoviesTheaters.Select(mt => mt.MovieId).Contains(x.Id));
        }

        if (moviesFilterDTO.UpcomingReleases)
        {
            var today = DateTime.Today;
            moviesQueryable = moviesQueryable.Where(x => x.ReleaseDate > today);
        }

        if (moviesFilterDTO.GenreId != 0)
        {
            moviesQueryable = moviesQueryable
                .Where(x => x.MoviesGenres.Select(mg => mg.GenreId)
                .Contains(moviesFilterDTO.GenreId));
        }

        await HttpContext.InsertPaginationParametersInHeader(moviesQueryable);

        var movies = await moviesQueryable
            .Paginate(moviesFilterDTO.Pagination)
            .ProjectTo<MovieDTO>(mapper.ConfigurationProvider)
            .ToListAsync();

        return movies;
    }

    [HttpGet("postget")]
    public async Task<ActionResult<MoviePostGetDTO>> PostGet()
    {
        var genres = await context.Genres
            .OrderBy(x => x.Name)
            .ProjectTo<GenreDTO>(mapper.ConfigurationProvider)
            .ToListAsync();
        var theaters = await context.Theaters
            .OrderBy(x => x.Name)
            .ProjectTo<TheaterDTO>(mapper.ConfigurationProvider)
            .ToListAsync();

        var response = new MoviePostGetDTO
        {
            Genres = mapper.Map<List<GenreDTO>>(genres),
            Theaters = mapper.Map<List<TheaterDTO>>(theaters)
        };
        return response;
    }

    [HttpPost]
    public async Task<CreatedAtRouteResult> Post([FromForm] MovieCreationDTO movieCreationDTO)
    {
        var movie = mapper.Map<Movie>(movieCreationDTO);

        if (movieCreationDTO.Poster is not null)
        {
            var url = await fileStorage.Store(container, movieCreationDTO.Poster);
            movie.Poster = url;
        }

        AssignActorsOrder(movie);
        context.Add(movie);
        await context.SaveChangesAsync();
        await outputCacheStore.EvictByTagAsync(cacheTag, default);
        var movieDTO = mapper.Map<MovieDTO>(movie);
        return CreatedAtRoute("GetMovieById", new { id = movie.Id }, movieDTO);
    }

    [HttpGet("putget/{id:int}")]
    public async Task<ActionResult<MoviesPutGetDTO>> PutGet(int id)
    {
        var movie = await context.Movies
            .ProjectTo<MovieDetailsDTO>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (movie is null)
            return NotFound();

        var selectedGenres = movie.Genres.Select(x => x.Id).ToList();
        var nonSelectedGenres = await context.Genres.Where(g => !selectedGenres.Contains(g.Id))
            .ProjectTo<GenreDTO>(mapper.ConfigurationProvider)
            .ToListAsync();
        
        var selectedTheaters = movie.Theaters.Select(x => x.Id).ToList();
        var nonSelectedTheaters = await context.Theaters.Where(t => !selectedTheaters.Contains(t.Id))
            .ProjectTo<TheaterDTO>(mapper.ConfigurationProvider)
            .ToListAsync();

        var response = new MoviesPutGetDTO
        {
            Movie = movie,
            SelectedGenres = movie.Genres,
            NonSelectedGenres = nonSelectedGenres,
            SelectedTheaters = movie.Theaters,
            NonSelectedTheaters = nonSelectedTheaters,
            Actors = movie.Actors
        };

        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromForm] MovieCreationDTO movieCreationDTO)
    {
        var movie = await context.Movies
            .Include(x => x.MoviesActors)
            .Include(x => x.MoviesGenres)
            .Include(x => x.MoviesTheaters)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (movie is null)
            return NotFound();

        movie = mapper.Map(movieCreationDTO, movie);

        if (movieCreationDTO.Poster is not null)
        {
            movie.Poster = await fileStorage.Edit(movie.Poster, 
                container, movieCreationDTO.Poster);
        }

        AssignActorsOrder(movie);

        await context.SaveChangesAsync();
        await outputCacheStore.EvictByTagAsync(cacheTag, default);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(x => x.Id == id);
        if (movie is null)
            return NotFound();

        
        context.Remove(movie);
        await context.SaveChangesAsync();
        await outputCacheStore.EvictByTagAsync(cacheTag, default);
        await fileStorage.Delete(movie.Poster, container);

        return NoContent();
    }

    private void AssignActorsOrder(Movie movie)
    {
        if (movie.MoviesActors is not null)
        {
            for (int i = 0; i < movie.MoviesActors.Count; i++)
            {
                movie.MoviesActors[i].Order = i;
            }
        }
    }
}

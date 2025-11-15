using System;
using MoviesAPI.Entities;

namespace MoviesAPI;

public class InMemoryRepository : IRepository
{
    private List<Genre> _genres;

    public InMemoryRepository()
    {
        _genres = new List<Genre>
        {
            new Genre { Id = 1, Name = "Comedy" },
            new Genre { Id = 2, Name = "Action" },
            new Genre { Id = 3, Name = "Drama" },
            new Genre { Id = 4, Name = "Horror" },
            new Genre { Id = 5, Name = "Sci-Fi" }
        };
    }

    public List<Genre> GetAllGenres()
    {
        return _genres;
    }

    public Genre? GetById(int id)
    {
        return _genres.FirstOrDefault(g => g.Id == id);
    }

    public bool Exists(string name)
    {
        return _genres.Any(g => g.Name == name);    // .Equals(name, StringComparison.OrdinalIgnoreCase)
    }

    public int Create(Genre genre)
    {
        int newId = _genres.Max(g => g.Id) + 1;
        genre.Id = newId;
        _genres.Add(genre);
        return newId;
    }
}

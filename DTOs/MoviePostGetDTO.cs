using System;

namespace MoviesAPI.DTOs;

public class MoviePostGetDTO
{
    public List<GenreDTO> Genres { get; set; } = new();
    public List<TheaterDTO> Theaters { get; set; } = new();
}

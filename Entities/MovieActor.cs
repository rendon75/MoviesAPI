using System;
using System.ComponentModel.DataAnnotations;

namespace MoviesAPI.Entities;

public class MovieActor
{
    public int MovieId { get; set; }
    public int ActorId { get; set; }
    public int Order { get; set; }
    [StringLength(150)]
    public required string Character { get; set; }
    public Movie Movie { get; set; } = null!;
    public Actor Actor { get; set; } = null!;
}

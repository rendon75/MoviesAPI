using System;
using System.ComponentModel.DataAnnotations;
using MoviesAPI.Validations;

namespace MoviesAPI.Entities;

public class Genre
{
    public int Id { get; set; }
    [Required(ErrorMessage = "You must fill the {0} field.")]
    [StringLength(50, ErrorMessage = "The {0} field must be a string with a maximum length of {1}.")]
    [FirstLetterUpppercase]
    public required string Name { get; set; }
}

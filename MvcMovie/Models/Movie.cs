using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MvcMovie.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Release Date")]
    [DataType(DataType.Date)]
    [BindRequired]
    public DateTime ReleaseDate { get; set; }

    [Required]
    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [BindRequired]
    [Range(typeof(decimal), "0.01", "100000.00",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    [DisplayFormat(DataFormatString = "{0:0.00}")]
    public decimal Price { get; set; }
}

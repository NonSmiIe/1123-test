using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.DTOs;

public class UpdateBookRequest
{
    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; init; }

    [Required(ErrorMessage = "Author is required.")]
    public string? Author { get; init; }

    [Required(ErrorMessage = "YearPublished is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "YearPublished must be greater than 0.")]
    public int? YearPublished { get; init; }

    [Required(ErrorMessage = "IsAvailable is required.")]
    public bool? IsAvailable { get; init; }
}

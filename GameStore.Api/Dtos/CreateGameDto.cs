using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto(
    [Required][StringLength(128)] string Name,
    [Required][StringLength(128)] string Genre,
    [Range(0.01, 1000.00)] decimal Price,
    DateOnly ReleaseDate
);
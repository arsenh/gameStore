using System;

namespace GameStore.Api.Models;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; } = string.Empty;
    public required Genre? Genre { get; set; }
    public required int GenreId { get; set; }
    public required decimal Price { get; set; }
    public required DateOnly ReleaseDate { get; set; }
}

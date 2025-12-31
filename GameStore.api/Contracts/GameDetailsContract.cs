namespace GameStore.api.Contracts;

public record class GameDetailsContract(
    int Id,
    string Name,
    int GenreId,
    decimal Price,
    DateOnly ReleaseDate
);

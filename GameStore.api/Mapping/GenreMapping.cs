using System;
using GameStore.api.Contracts;
using GameStore.api.Entities;

namespace GameStore.api.Mapping;

public static class GenreMapping
{
    public static GenreContract ToContract(this Genre genre)
    {
        return new GenreContract(genre.Id, genre.Name);
    }
}

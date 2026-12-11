namespace GamerGear.Domain.Repositories;

public record ProductFilter(
    string? Search = null,
    string? Category = null,
    string? Brand = null,
    int? MinPrice = null,
    int? MaxPrice = null,
    string? Sort = null);

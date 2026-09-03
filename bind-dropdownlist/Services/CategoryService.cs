namespace BindDropDownList.Services;

public record Category(int Id, string Name);

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
}

/// <summary>
/// In-memory stand-in for a database-backed service. In a real app this
/// would query SQL Server 2022 through EF Core 9 and return the entities.
/// </summary>
public class CategoryService : ICategoryService
{
    private static readonly IReadOnlyList<Category> Data =
    [
        new(1, "Laptops"),
        new(2, "Phones"),
        new(3, "Accessories"),
        new(4, "Monitors")
    ];

    public Task<IReadOnlyList<Category>> GetCategoriesAsync() =>
        Task.FromResult(Data);
}

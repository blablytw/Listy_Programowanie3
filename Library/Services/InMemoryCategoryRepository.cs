using Library.Models;

namespace Library.Services;

public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _items = SeedData.CreateCategories();

    public Task<IReadOnlyList<Category>> GetAllAsync()
    {
        IReadOnlyList<Category> result = _items.Select(c => new Category { Id = c.Id, Name = c.Name }).ToList();
        return Task.FromResult(result);
    }
}

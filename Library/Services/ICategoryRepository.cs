using Library.Models;

namespace Library.Services;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync();
}

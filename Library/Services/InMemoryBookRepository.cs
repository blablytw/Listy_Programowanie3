using Library.Models;

namespace Library.Services;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _items = SeedData.CreateBooks();
    private readonly List<Category> _categories = SeedData.CreateCategories();

    // Tryb testowy z Etapu 4: AddAsync rzuca wyjątek
    public bool FailOnAdd { get; set; }

    // Zwracamy kopie. Bez kopii edycja w formularzu zmieniałaby obiekt na liście repozytorium
    // i "Odśwież" bez zapisu nie przywróciłoby starych danych (uzupełnij po własnym teście)
    private Book Copy(Book b)
    {
        var c = b.Clone();
        c.CategoryName = _categories.FirstOrDefault(x => x.Id == c.CategoryId)?.Name ?? "";
        return c;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync()
    {
        IReadOnlyList<Book> result = _items.Select(Copy).ToList();
        return Task.FromResult(result);
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        var found = _items.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(found is null ? null : Copy(found));
    }

    public Task<int> AddAsync(Book book)
    {
        if (FailOnAdd) throw new InvalidOperationException("Simulated data layer failure.");
        var copy = book.Clone();
        copy.Id = _items.Count == 0 ? 1 : _items.Max(b => b.Id) + 1;
        _items.Add(copy);
        return Task.FromResult(copy.Id);
    }

    public Task UpdateAsync(Book book)
    {
        int index = _items.FindIndex(b => b.Id == book.Id);
        if (index < 0) throw new KeyNotFoundException($"Book {book.Id} not found.");
        _items[index] = book.Clone();
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _items.RemoveAll(b => b.Id == id);
        return Task.CompletedTask;
    }
}

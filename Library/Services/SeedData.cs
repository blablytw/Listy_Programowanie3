using Library.Models;

namespace Library.Services;

// Te same dane są w baza.sql (te same Id)
public static class SeedData
{
    public static List<Category> CreateCategories() => new()
    {
        new() { Id = 1, Name = "Fantasy" },
        new() { Id = 2, Name = "Science Fiction" },
        new() { Id = 3, Name = "Crime" },
        new() { Id = 4, Name = "Non-fiction" },
    };

    public static List<Book> CreateBooks() => new()
    {
        Make(1, "The Hobbit", "J.R.R. Tolkien", 1937, 1, true),
        Make(2, "The Last Wish", "Andrzej Sapkowski", 1993, 1, false),
        Make(3, "Forgotten Legends", "Anonymous", null, 1, false),
        Make(4, "Dune", "Frank Herbert", 1965, 2, true),
        Make(5, "Solaris", "Stanisław Lem", 1961, 2, false),
        Make(6, "Lost Signal", "Unknown Author", null, 2, false),
        Make(7, "Murder on the Orient Express", "Agatha Christie", 1934, 3, true),
        Make(8, "The Girl with the Dragon Tattoo", "Stieg Larsson", 2005, 3, false),
        Make(9, "Sapiens", "Yuval Noah Harari", 2011, 4, true),
        Make(10, "Family Cookbook", "Anonymous", null, 4, false),
    };

    private static Book Make(int id, string title, string author, int? year, int categoryId, bool isRead) =>
        new() { Id = id, Title = title, Author = author, PublishYear = year, CategoryId = categoryId, IsRead = isRead };
}

namespace Library.Models;

// Kategoria nie musi powiadamiać o zmianach: nie edytujemy jej w UI, jest tylko słownikiem
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

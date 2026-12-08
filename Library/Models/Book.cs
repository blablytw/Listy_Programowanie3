using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Library.Models;

// Książka musi powiadamiać o zmianach: edytujemy ją w formularzu, a lista (DataGrid) ma odświeżać się na bieżąco
public partial class Book : ObservableValidator
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Title is required.")]
    private string title = "";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Author is required.")]
    private string author = "";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(Book), nameof(ValidateYear))]
    private int? publishYear;

    [ObservableProperty]
    private int categoryId;

    [ObservableProperty]
    private bool isRead;

    // Tylko do wyświetlania na liście
    [ObservableProperty]
    private string categoryName = "";

    public static ValidationResult? ValidateYear(int? year, ValidationContext context)
    {
        int max = DateTime.Now.Year;
        if (year is null || (year >= 1450 && year <= max)) return ValidationResult.Success;
        return new ValidationResult($"Year must be between 1450 and {max}.");
    }

    public void ValidateAll() => ValidateAllProperties();

    public Book Clone() => new()
    {
        Id = Id, Title = Title, Author = Author, PublishYear = PublishYear,
        CategoryId = CategoryId, IsRead = IsRead, CategoryName = CategoryName
    };
}

using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models;
using Library.Services;

namespace Library.ViewModels;

// Generator z [ObservableProperty] pisze za nas: publiczną właściwość, pole z setterem,
// wywołanie OnPropertyChanged oraz partial metody On...Changing/Changed.
// [RelayCommand] generuje właściwość *Command (IRelayCommand / IAsyncRelayCommand).
// Uzupełnij własnymi obserwacjami po zajrzeniu w wygenerowany kod (F12)
public partial class MainViewModel : ObservableObject
{
    private readonly IBookRepository _books;
    private readonly ICategoryRepository _categories;
    private readonly IDialogService _dialog;

    [ObservableProperty]
    private ObservableCollection<Book> books = new();

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private Book? selectedBook;

    [ObservableProperty]
    private string message = "";

    public MainViewModel(IBookRepository books, ICategoryRepository categories, IDialogService dialog)
    {
        _books = books;
        _categories = categories;
        _dialog = dialog;
    }

    partial void OnSelectedBookChanged(Book? oldValue, Book? newValue)
    {
        if (oldValue is not null) oldValue.ErrorsChanged -= OnErrorsChanged;
        if (newValue is not null) newValue.ErrorsChanged += OnErrorsChanged;
    }

    private void OnErrorsChanged(object? sender, DataErrorsChangedEventArgs e) =>
        SaveCommand.NotifyCanExecuteChanged();

    private bool CanSave() => SelectedBook is { HasErrors: false };
    private bool CanDelete() => SelectedBook is not null;

    private async Task LoadAsync(int? selectId)
    {
        try
        {
            var cats = await _categories.GetAllAsync();
            var items = await _books.GetAllAsync();
            Categories = new ObservableCollection<Category>(cats);
            Books = new ObservableCollection<Book>(items);
            SelectedBook = selectId is int id ? Books.FirstOrDefault(b => b.Id == id) : null;
            Message = $"Loaded {Books.Count} books.";
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    [RelayCommand]
    private Task RefreshAsync() => LoadAsync(SelectedBook?.Id);

    [RelayCommand]
    private async Task AddAsync()
    {
        try
        {
            var book = new Book
            {
                Title = "New book",
                Author = "Unknown",
                CategoryId = Categories.FirstOrDefault()?.Id ?? 1
            };
            int id = await _books.AddAsync(book);
            await LoadAsync(id);
            Message = $"Added book with Id {id}.";
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        if (SelectedBook is null) return;
        SelectedBook.ValidateAll();
        if (SelectedBook.HasErrors)
        {
            _dialog.Info("Fix the highlighted fields first.");
            return;
        }
        try
        {
            int id = SelectedBook.Id;
            await _books.UpdateAsync(SelectedBook);
            await LoadAsync(id);
            Message = "Saved.";
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteAsync()
    {
        if (SelectedBook is null) return;
        if (!_dialog.Confirm($"Delete \"{SelectedBook.Title}\"?")) return;
        try
        {
            await _books.DeleteAsync(SelectedBook.Id);
            await LoadAsync(null);
            Message = "Deleted.";
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }
}

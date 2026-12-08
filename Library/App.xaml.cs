using System.Windows;
using Library.Services;
using Library.ViewModels;
using Library.Views;

namespace Library;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // dane w pamięci
        //ICategoryRepository categories = new InMemoryCategoryRepository();
        //IBookRepository books = new InMemoryBookRepository();
        //Sql baza
        ICategoryRepository categories = new SqlCategoryRepository(AppConfig.ConnectionString);
        IBookRepository books = new SqlBookRepository(AppConfig.ConnectionString);

        var vm = new MainViewModel(books, categories, new MessageBoxDialogService());
        new MainWindow { DataContext = vm }.Show();
    }
}
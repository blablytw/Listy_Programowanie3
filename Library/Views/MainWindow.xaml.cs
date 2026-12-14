using System.Windows;
using Library.ViewModels;

namespace Library.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Konstruktor ViewModelu nie może czekać na dane (nie jest async), a UI jeszcze nie istnieje,
        // dlatego ładowanie startowe odpalamy dopiero po Loaded
        Loaded += (_, _) => ((MainViewModel)DataContext).RefreshCommand.Execute(null);
    }
}

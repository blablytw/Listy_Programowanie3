using System.Windows;

namespace Library.Services;

public class MessageBoxDialogService : IDialogService
{
    public bool Confirm(string message) =>
        MessageBox.Show(message, "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void Info(string message) =>
        MessageBox.Show(message, "Info", MessageBoxButton.OK, MessageBoxImage.Information);
}

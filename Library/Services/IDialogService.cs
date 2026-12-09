namespace Library.Services;

public interface IDialogService
{
    bool Confirm(string message);
    void Info(string message);
}

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

public class MainViewModel : INotifyPropertyChanged
{
    private string _username = string.Empty;
    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            OnPropertyChanged();
        }
    }

    public ICommand GreetCommand { get; }

    public MainViewModel()
    {
        GreetCommand = new RelayCommand(ExecuteGreet, CanExecuteGreet);
    }

    public bool CanExecuteGreet(object? parameter)
    {
        return !string.IsNullOrWhiteSpace(Username);
    }

    public void ExecuteGreet(object? parameter)
    {
        string role = parameter?.ToString() ?? "User";
        MessageBox.Show($"Hello {Username}, Welcome to your role as {role}!");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

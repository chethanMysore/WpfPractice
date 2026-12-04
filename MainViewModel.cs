using System.ComponentModel;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

public class MainViewModel : INotifyPropertyChanged
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri(
            ConfigurationManager.AppSettings["ApiBaseUrl"]
                ?? throw new InvalidOperationException("ApiBaseUrl is missing in App Config.")
        ),
    };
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
    public ICommand PingSentix { get; }

    public MainViewModel()
    {
        GreetCommand = new RelayCommand(ExecuteGreet, CanExecuteGreet);
        PingSentix = new RelayCommand(ExecutePingSentix, CanExecutePingSentix);
    }

    public bool CanExecuteGreet(object? parameter)
    {
        return !string.IsNullOrWhiteSpace(Username);
    }

    public bool CanExecutePingSentix(object? parameter)
    {
        return true;
    }

    public void ExecuteGreet(object? parameter)
    {
        string role = parameter?.ToString() ?? "User";
        MessageBox.Show($"Hello {Username}, Welcome to your role as {role}!");
    }

    public async void ExecutePingSentix(object? parameter)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<PlainResponse>("");
            MessageBox.Show($"Sentix says - {res?.Message}");
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Error connecting to Sentix - {ex.Message}");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

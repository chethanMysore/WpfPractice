using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

public class MainViewModel : INotifyPropertyChanged
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri(
            ConfigurationManager.AppSettings["ApiBaseUrl"]
                ?? throw new InvalidOperationException("ApiBaseUrl is missing in App Config.")
        ),
    };

    // private string _username = string.Empty;
    // public string Username
    // {
    //     get => _username;
    //     set
    //     {
    //         _username = value;
    //         OnPropertyChanged();
    //     }
    // }
    private WindowState _windowState = WindowState.Normal;
    private bool _showLoader = false;
    private bool _showPreviewImg = false;
    private bool _showPreviewRes = false;
    private ImageSource? _previewImg;
    private ImageSource? _previewRes;
    private string? _b64Img;
    public WindowState WinState
    {
        get => _windowState;
        set
        {
            _windowState = value;
            OnPropertyChanged();
        }
    }
    public bool ShowLoader
    {
        get => _showLoader;
        set
        {
            _showLoader = value;
            OnPropertyChanged();
        }
    }
    public bool ShowPreviewImg
    {
        get => _showPreviewImg;
        set
        {
            _showPreviewImg = value;
            OnPropertyChanged();
        }
    }
    public bool ShowPreviewRes
    {
        get => _showPreviewRes;
        set
        {
            _showPreviewRes = value;
            OnPropertyChanged();
        }
    }
    public ImageSource? PreviewImage
    {
        get => _previewImg;
        set
        {
            _previewImg = value;
            OnPropertyChanged();
        }
    }
    public ImageSource? PreviewResponse
    {
        get => _previewRes;
        set
        {
            _previewRes = value;
            OnPropertyChanged();
        }
    }
    public string? B64Img
    {
        get => _b64Img;
        set
        {
            _b64Img = value;
            OnPropertyChanged();
        }
    }

    public static BitmapImage CreateBitmapImgFromFile(string filePth)
    {
        BitmapImage bitmapImg = new();
        bitmapImg.BeginInit();
        bitmapImg.CacheOption = BitmapCacheOption.OnLoad;
        bitmapImg.UriSource = new Uri(filePth, UriKind.Absolute);
        bitmapImg.EndInit();
        bitmapImg.Freeze();
        return bitmapImg;
    }

    public static BitmapImage CreateBitmapImgFromB64(string b64Str)
    {
        var commaIdx = b64Str.IndexOf(',');
        if (commaIdx >= 0)
        {
            b64Str = b64Str[(commaIdx + 1)..];
        }
        byte[] imgBytes = Convert.FromBase64String(b64Str);
        using var memStream = new MemoryStream(imgBytes);
        BitmapImage bitmapImg = new();
        bitmapImg.BeginInit();
        bitmapImg.CacheOption = BitmapCacheOption.OnLoad;
        bitmapImg.StreamSource = memStream;
        bitmapImg.EndInit();
        bitmapImg.Freeze();
        return bitmapImg;
    }

    public static string ConvertToBase64(BitmapImage? bitmapImg)
    {
        if (bitmapImg == null)
            return string.Empty;
        BitmapEncoder encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmapImg));

        using var memoryStream = new MemoryStream();
        encoder.Save(memoryStream);
        byte[] imgBytes = memoryStream.ToArray();
        return Convert.ToBase64String(imgBytes);
    }

    // public ICommand GreetCommand { get; }
    public ICommand MaximizeWindow { get; }
    public ICommand MinimizeWindow { get; }
    public ICommand CloseWindow { get; }
    public ICommand PingSentix { get; }
    public ICommand SelectImage { get; }

    public MainViewModel()
    {
        // GreetCommand = new RelayCommand(ExecuteGreet, CanExecuteGreet);
        MaximizeWindow = new RelayCommand(ExecuteMaximizeWindow);
        MinimizeWindow = new RelayCommand(ExecuteMinimizeWindow);
        CloseWindow = new RelayCommand(ExecuteCloseWindow);
        PingSentix = new RelayCommand(ExecutePingSentix);
        SelectImage = new RelayCommand(ExecuteSelectImage);
    }

    // public bool CanExecuteGreet(object? parameter)
    // {
    //     return !string.IsNullOrWhiteSpace(Username);
    // }
    // public void ExecuteGreet(object? parameter)
    // {
    //     string role = parameter?.ToString() ?? "User";
    //     MessageBox.Show($"Hello {Username}, Welcome to your role as {role}!");
    // }

    public void ExecuteMaximizeWindow(object? parameter)
    {
        Console.WriteLine(
            $"Inside ExecuteMaximizeWindow and current WindowState={WinState.ToString()}"
        );
        WinState = WinState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    public void ExecuteMinimizeWindow(object? parameter)
    {
        WinState = WindowState.Minimized;
    }

    public void ExecuteCloseWindow(object? parameter) => OnRequestClose();

    // public bool CanExecutePingSentix(object? parameter)
    // {
    //     return true;
    // }

    public async void ExecutePingSentix(object? parameter)
    {
        ShowLoader = true;
        try
        {
            var res = await _httpClient.GetFromJsonAsync<PlainResponse>("");
            MessageBox.Show($"Sentix says - {res?.Message}");
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Error connecting to Sentix - {ex.Message}");
        }
        finally
        {
            ShowLoader = false;
        }
    }

    // public bool CanExecuteSelectImage(object? parameter)
    // {
    //     return true;
    // }

    public async void ExecuteSelectImage(object? parameter)
    {
        try
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select an Image!",
                Filter =
                    "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
            };
            if (openFileDialog.ShowDialog() == true)
            {
                string? selectedFilePth = openFileDialog.FileName;
                if (!string.IsNullOrWhiteSpace(selectedFilePth))
                {
                    ShowLoader = true;
                    ShowPreviewImg = true;
                    PreviewImage = CreateBitmapImgFromFile(selectedFilePth);
                    B64Img = ConvertToBase64(PreviewImage as BitmapImage);

                    EdgeBoundaryRequest req = new()
                    {
                        ImgData = B64Img,
                        ImgMimeType = ConfigurationManager.AppSettings["ImgMimeType"]
                            ?? throw new InvalidOperationException(
                                "ImgMimeType is missing in App Config."
                            ),
                    };
                    HttpResponseMessage res = await _httpClient.PostAsJsonAsync(
                        "edges/boundary",
                        req
                    );
                    res.EnsureSuccessStatusCode();
                    ShowPreviewRes = true;

                    var result = await res.Content.ReadFromJsonAsync<EdgeBoundaryResponse>();
                    if (result == null)
                    {
                        MessageBox.Show("Sentix response is null!");
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(result.Error))
                        {
                            MessageBox.Show($"Sentix says - {result.Error}");
                        }
                        // MessageBox.Show($"Sentix responded with - {result.OpImg}");
                        if (!string.IsNullOrWhiteSpace(result.OpImg))
                            PreviewResponse = CreateBitmapImgFromB64(result.OpImg);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading image - {ex.Message}");
        }
        finally
        {
            ShowLoader = false;
        }
    }

    public event Action? RequestClose;

    public void OnRequestClose()
    {
        RequestClose?.Invoke();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

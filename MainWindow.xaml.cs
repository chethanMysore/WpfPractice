using System.Runtime.Intrinsics.X86;
using System.Windows;
using System.Windows.Media;

namespace WpfPractice
{
    public partial class MainWindow : Window
    {
        private int _count = 0;

        public MainWindow()
        {
            InitializeComponent();
            var vm = new MainViewModel();
            vm.RequestClose += Close;
            DataContext = vm;
        }

        // private void OnButtonClick(object sender, RoutedEventArgs e)
        // {
        //     _count++;
        //     CounterText.Text = $"Button clicked: {_count} times";
        // }
        // private void MainWindow_StateChanged(object sender, EventArgs e)
        // {
        //     if (WindowState == WindowState.Maximized)
        //     {
        //         RootGrid.Margin = new Thickness(7);
        //         MaxRestoreIcon.Data = (Geometry)FindResource("RestoreIcon");
        //     }
        //     else
        //     {
        //         RootGrid.Margin = new Thickness(0);
        //         MaxRestoreIcon.Data = (Geometry)FindResource("MaximizeIcon");
        //     }
        // }

        // private void Minimize_Click(object sender, RoutedEventArgs e) =>
        //     WindowState = WindowState.Minimized;

        // private void Maximize_Click(object sender, RoutedEventArgs e)
        // {
        //     WindowState =
        //         WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        // }

        // private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}

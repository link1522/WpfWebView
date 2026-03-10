using System.Windows;

namespace WpfWebView;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        FullScreen();
    }

    private void FullScreen()
    {
        WindowState = WindowState.Maximized;
        Width = SystemParameters.PrimaryScreenWidth;
        Height = SystemParameters.PrimaryScreenHeight;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        webView.Source = new Uri("https://example.com");
        await webView.EnsureCoreWebView2Async();
    }

    private void Button_Test_1(object sender, RoutedEventArgs e)
    {
        new Thread(() =>
        {
            MessageBox.Show("Hi");
        }).Start();
    }

    private void Button_Test_2(object sender, RoutedEventArgs e)
    {
        new Thread(() =>
        {
            MessageBox.Show("Hi 2");
        }).Start();
    }
}
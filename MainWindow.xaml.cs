using System.Text.Json;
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
        webView.Source = new Uri("http://localhost:5173");
        await webView.EnsureCoreWebView2Async();
        webView.CoreWebView2.AddHostObjectToScript("bridge", new JSBridge());
    }

    private void Button_Show_Alert(object sender, RoutedEventArgs e)
    {
        webView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new { command = "show-alert", message = "message from wpf" }));
    }

    private void Button_Clear_Message(object sender, RoutedEventArgs e)
    {
        webView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new { command = "clear-message" }));
    }
}
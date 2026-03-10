using System.Windows;

namespace WpfWebView
{
    public class JSBridge
    {
        public void ShowMessageBox(string message)
        {
            new Thread(() => { MessageBox.Show(message); }).Start();
        }
    }
}

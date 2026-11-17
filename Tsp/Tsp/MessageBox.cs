using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Tsp
{
    /// <summary>
    /// Minimal replacement for WPF's MessageBox - Avalonia has no built-in MessageBox.
    /// </summary>
    public static class MessageBox
    {
        public static Task Show(Window owner, string message)
        {
            var okButton = new Button
            {
                Content = "OK",
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            };

            var window = new Window
            {
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                ShowInTaskbar = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(15),
                    Children =
                    {
                        new TextBlock { Text = message, MaxWidth = 400, TextWrapping = TextWrapping.Wrap },
                        okButton
                    }
                }
            };

            okButton.Click += (sender, e) => window.Close();

            return window.ShowDialog(owner);
        }
    }
}

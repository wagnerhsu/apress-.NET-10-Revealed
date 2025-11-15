#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property EnableWindowsTargeting=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishAot=false

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application app = new();
        Window window = new()
        {
            Title = "WPF File-Based App",
            Width = 500,
            Height = 300,
            Content = BuildContent()
        };

        app.Run(window);
    }

    private static UIElement BuildContent()
    {
        TextBlock statusText = new()
        {
            Text = "Click the button to show the current time.",
            Margin = new Thickness(0, 0, 0, 16),
            FontSize = 14
        };

        Button showTimeButton = new()
        {
            Content = "Show Time",
            Width = 120,
            Height = 40,
            HorizontalAlignment = HorizontalAlignment.Left
        };

        showTimeButton.Click += (_, _) =>
        {
            statusText.Text = $"Current time: {DateTime.Now:T}";
            statusText.Foreground = Brushes.DarkSlateBlue;
        };

        StackPanel layout = new()
        {
            Margin = new Thickness(24),
            VerticalAlignment = VerticalAlignment.Center
        };

        layout.Children.Add(new TextBlock
        {
            Text = "Welcome to your file-based WPF app!",
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 12)
        });
        layout.Children.Add(statusText);
        layout.Children.Add(showTimeButton);

        return layout;
    }
}

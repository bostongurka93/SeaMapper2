using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.ViewModels;

namespace SeaMapper2;

public partial class Farled : Window
{
    public Farled()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var farledWindow = new Farled()
        {
            Title = Lang.Resources.Farled,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        farledWindow.Show(parent);
    }
}
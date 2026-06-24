using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.ViewModels;

namespace SeaMapper2;

public partial class Vajning : Window
{
    public Vajning()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var vajningWindow = new Vajning()
        {
            Title = Lang.Resources.Vajning,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        vajningWindow.Show(parent);
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.ViewModels;

namespace SeaMapper2;

public partial class Hinder : Window
{
    public Hinder()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var hinderWindow = new Hinder()
        {
            Title = Lang.Resources.Hinder,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        hinderWindow.Show(parent);
    }
}
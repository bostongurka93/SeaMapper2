using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.ViewModels;

namespace SeaMapper2;

public partial class Ovrigt : Window
{
    public Ovrigt()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var ovrigtWindow = new Ovrigt()
        {
            Title = Lang.Resources.Ovrigt,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        ovrigtWindow.Show(parent);
    }
}
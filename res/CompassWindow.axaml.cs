using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.ViewModels;

namespace SeaMapper2.res;

public partial class CompassWindow : Window
{
    public CompassWindow()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var compass = new CompassWindow()
        {
            Title = Lang.Resources.Compass,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };

        var img1 = compass.FindControl<Image>("Comp1");
        var img2 = compass.FindControl<Image>("Comp2");
        var img3 = compass.FindControl<Image>("Comp3");
        var canvas = compass.FindControl<Canvas>("canvas");

        if (img1 == null || img2 == null || img3 == null || canvas == null)
            return;

        if (parent != null)
            compass.Show(parent);
        else compass.Show();

        vm.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(vm.AngleInt))
            {
                double windowOffset = compass.Width / 2;
                double imageOffset = 1;

                Canvas.SetRight(img1, vm.AngleInt * imageOffset + windowOffset - 160);
                Canvas.SetRight(img2, vm.AngleInt * imageOffset + windowOffset - 360 - 160);
                Canvas.SetRight(img3, vm.AngleInt * imageOffset + windowOffset + 360 - 160);
            }
        };
    }
}
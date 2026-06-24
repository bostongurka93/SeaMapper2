using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SeaMapper2.MDI;
using SeaMapper2.Model;
using SeaMapper2.ViewModels;

namespace SeaMapper2.Document;

public partial class GenerateCoords : Window
{
    public GenerateCoords()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var coordsWindow = new GenerateCoords()
        {
            Title = Lang.Resources.GenerateCoords,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        var ng = coordsWindow.FindControl<TextBox>("NG");
        var nm = coordsWindow.FindControl<TextBox>("NM");
        var nth = coordsWindow.FindControl<TextBox>("NTh");
        var eg = coordsWindow.FindControl<TextBox>("EG");
        var em = coordsWindow.FindControl<TextBox>("EM");
        var eth = coordsWindow.FindControl<TextBox>("ETh");
        var nextButton = coordsWindow.FindControl<Button>("NextButton");
        var nextButtonLabel = coordsWindow.FindControl<TextBlock>("NextButtonLabel");
        var instructionLabel = coordsWindow.FindControl<TextBlock>("InstructionLabel");
        if (ng == null || nm == null || nth == null || eg == null || em == null || eth == null || nextButton == null || nextButtonLabel == null || instructionLabel == null)
        {
            return;
        }

        MDIWindow? activeWindow = null;
        foreach (var w in vm.Windows)
        {
            if (w.IsActive)
                activeWindow = w;
        }

        if (activeWindow == null || activeWindow.Document == null)
        {
            return;
        }

        // Kanske inte best practice men initialierar dem för att kunna använda senare
        Point p1 = new Point(1, 1);
        Point p2 = new Point(1, 1);
        Coordinate c1 = new Coordinate(0, 0);
        Coordinate c2 = new Coordinate(10, 10);

        int windowState = 0;

        instructionLabel.Text = Lang.Resources.ClickUL;
        nextButtonLabel.Text = Lang.Resources.Next;

        nextButton.Click += (sender, eventArgs) =>
        {
            switch (windowState)
            {
                case 0:
                    if (ng.Text == null || eg.Text == null)
                    {
                        return;
                    }
                    try
                    {
                        // Läs in värdena direkt som tal
                        decimal n = decimal.Parse(ng.Text) + (decimal.Parse(nm.Text + "." + nth.Text, CultureInfo.InvariantCulture) / 60m);
                        decimal e = decimal.Parse(eg.Text) + (decimal.Parse(em.Text + "." + eth.Text, CultureInfo.InvariantCulture) / 60m);

                        c1 = new Coordinate(n, e);
                    }
                    catch
                    {
                        instructionLabel.Text = Lang.Resources.NotCoord;
                        return;
                    }
                    p1 = activeWindow.Document.ClickPos.AsPoint;
                    instructionLabel.Text = Lang.Resources.ClickLR;
                    nextButtonLabel.Text = Lang.Resources.Finish;
                    windowState = 1;
                    break;
                case 1:
                    if (ng.Text == null || eg.Text == null)
                    {
                        return;
                    }
                    try
                    {
                        // Läs in värdena direkt som tal
                        decimal n = decimal.Parse(ng.Text) + (decimal.Parse(nm.Text + "." + nth.Text, CultureInfo.InvariantCulture) / 60m);
                        decimal e = decimal.Parse(eg.Text) + (decimal.Parse(em.Text + "." + eth.Text, CultureInfo.InvariantCulture) / 60m);

                        c2 = new Coordinate(n, e);
                    }
                    catch
                    {
                        instructionLabel.Text = Lang.Resources.NotCoord;
                        return;
                    }
                    p2 = activeWindow.Document.ClickPos.AsPoint;
                    try // Fixar lite divition med 0 problem & om de är samma koordinater
                    {
                        decimal coordRatioHeight = (c1.N - c2.N) / (decimal)(p2.Y - p1.Y);
                        decimal coordRatioWidth = (c2.E - c1.E) / (decimal)(p2.X - p1.X);
                        activeWindow.Document.Chart.Coordinates[0] = new Coordinate(c1.N + (decimal)p1.Y * coordRatioHeight, c1.E - (decimal)p1.X * coordRatioWidth);
                        activeWindow.Document.Chart.Coordinates[1] = new Coordinate(c2.N - (decimal)(activeWindow.Document.Chart.Points[1].Y - p2.Y) * coordRatioHeight, c1.E + (decimal)(activeWindow.Document.Chart.Points[1].X - p1.X) * coordRatioWidth);
                        activeWindow.Document.Chart.UL = activeWindow.Document.Chart.Coordinates[0];
                        activeWindow.Document.Chart.LR = activeWindow.Document.Chart.Coordinates[1];
                        Debug.WriteLine(activeWindow.Document.Chart.Coordinates[0]);
                        Debug.WriteLine(activeWindow.Document.Chart.Coordinates[1]);
                        coordsWindow.Close();
                    }
                    catch
                    {
                        instructionLabel.Text = Lang.Resources.NotCoord2;
                        return;
                    }
                    break;
            }
        };

        if (parent != null)
            coordsWindow.Show(parent);
        else coordsWindow.Show();
    }
}
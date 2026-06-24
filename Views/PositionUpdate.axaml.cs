using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using SeaMapper2.MDI;
using SeaMapper2.Model;
using SeaMapper2.ViewModels;

namespace SeaMapper2.Views
{
    partial class PositionUpdateWindow : Window
    {
        public PositionUpdateWindow()
        {
            AvaloniaXamlLoader.Load(this);
            WindowDecorations = WindowDecorations.Full;
        }

        public static void Show(Window parent, MainWindowViewModel vm)
        {
            var positionWindow = new PositionUpdateWindow()
            {
                Title = Lang.Resources.UpdatePosition,
                RequestedThemeVariant = parent.RequestedThemeVariant
            };
            var ng = positionWindow.FindControl<TextBox>("NG");
            var nm = positionWindow.FindControl<TextBox>("NM");
            var nth = positionWindow.FindControl<TextBox>("NTh");
            var eg = positionWindow.FindControl<TextBox>("EG");
            var em = positionWindow.FindControl<TextBox>("EM");
            var eth = positionWindow.FindControl<TextBox>("ETh");
            var posUpdate = positionWindow.FindControl<Button>("PosUpdateButton");
            var closeButton = positionWindow.FindControl<Button>("CloseButton");
            if (ng == null || nm == null || nth == null || eg == null || em == null || eth == null || posUpdate == null || closeButton == null)
            {
                return;
            }

            MDIWindow? activeWindow = null;
            foreach (var w in vm.Windows)
            {
                if (w.IsActive)
                    activeWindow = w;
            }

            if (activeWindow != null && activeWindow.Document != null)
            {
                ng.Text = activeWindow.Document.NG;
                nm.Text = activeWindow.Document.NM;
                nth.Text = activeWindow.Document.NTh;
                
                eg.Text = activeWindow.Document.EG;
                em.Text = activeWindow.Document.EM;
                eth.Text = activeWindow.Document.ETh;
            }

            posUpdate.Click += (sender, eventArgs) =>
            {
                MDIWindow? activeWindow = null;
                foreach (var w in vm.Windows)
                {
                    if (w.IsActive)
                        activeWindow = w;
                }
                Coordinate coord = new Coordinate();
                if (ng.Text == null || eg.Text == null)
                {
                    return;
                }
                try
                {
                    // Läs in värdena direkt som tal
                    decimal n = decimal.Parse(ng.Text) + (decimal.Parse(nm.Text + "," + nth.Text) / 60m);
                    decimal e = decimal.Parse(eg.Text) + (decimal.Parse(em.Text + "," + eth.Text) / 60m);

                    coord = new Coordinate(n, e);
                }
                catch { return; }
                if (activeWindow == null || activeWindow.Document == null)
                    return;
                activeWindow.Document.PositionUpdateCommand(coord);
            };

            closeButton.Click += (sender, eventArgs) => { positionWindow.Close(); };
            if (parent != null)
                positionWindow.Show(parent);
            else positionWindow.Show();
        }
    }
}

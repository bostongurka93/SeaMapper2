using System;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using SeaMapper2.Model;

namespace SeaMapper2.Document
{
    partial class LoadChartWindow : Window
    {
        public LoadChartWindow()
        {
            AvaloniaXamlLoader.Load(this);
            WindowDecorations = WindowDecorations.Full;
        }

        public static Task<int> Show(Window parent, ChartProject chartProject)
        {
            var chartWindow = new LoadChartWindow()
            {
                Title = Lang.Resources.LoadChart,
                RequestedThemeVariant = parent.RequestedThemeVariant
            };
            int result = 0;
            var path = chartWindow.FindControl<TextBlock>("PathText");
            var name = chartWindow.FindControl<TextBlock>("NameText");
            var before = chartWindow.FindControl<Button>("Before");
            var after = chartWindow.FindControl<Button>("After");
            var close = chartWindow.FindControl<Button>("CloseButton");
            var id = chartWindow.FindControl<TextBlock>("ID");
            var width = chartWindow.FindControl<TextBlock>("WidthText");
            var height = chartWindow.FindControl<TextBlock>("HeightText");
            if (path == null || name == null || before == null || after == null || close == null || id == null || width == null || height == null)
            {
                var re = new TaskCompletionSource<int>();
                re.TrySetResult(0);
                return re.Task;
            }
            path.Text = chartProject.Path;
            if (chartProject.Charts[0].Name != null)
                name.Text = chartProject.Charts[0].Name;
            before.Click += (sender, e) =>
            {
                if (result == 0)
                    result = chartProject.Charts.Count - 1;
                else
                    result--;

                if (chartProject.Charts[result].Name != null)
                    name.Text = chartProject.Charts[result].Name;

                id.Text = result.ToString();
                width.Text = chartProject.Charts[result].GetWidth().ToString("0");
                height.Text = chartProject.Charts[result].GetHeight().ToString("0");
            };
            after.Click += (sender, e) =>
            {
                if (result == chartProject.Charts.Count - 1)
                    result = 0;
                else
                    result++;

                if (chartProject.Charts[result].Name != null)
                    name.Text = chartProject.Charts[result].Name;
                
                id.Text = result.ToString();
                width.Text = chartProject.Charts[result].GetWidth().ToString("0");
                height.Text = chartProject.Charts[result].GetHeight().ToString("0");

            };
            close.Click += (sender, e) =>
            {
                chartWindow.Close();
            };
            width.Text = chartProject.Charts[0].GetWidth().ToString("0");
            height.Text = chartProject.Charts[0].GetHeight().ToString("0");

            var tcs = new TaskCompletionSource<int>();
            chartWindow.Closed += delegate { tcs.TrySetResult(result); };
            if (parent != null)
                chartWindow.ShowDialog(parent);
            else chartWindow.Show();
            return tcs.Task;
        }
    }
}

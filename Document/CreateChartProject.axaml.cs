using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Metadata;
using Microsoft.Extensions.DependencyInjection;
using SeaMapper2.Model;
using SeaMapper2.ViewModels;
using SeaMapper2.res.Services;

namespace SeaMapper2.Document;

public partial class CreateChartProject : Window
{
    public CreateChartProject()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, MainWindowViewModel vm)
    {
        var positionWindow = new CreateChartProject()
        {
            Title = Lang.Resources.NewChart,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };
        var nameText = positionWindow.FindControl<TextBox>("NameText");
        var chartSource = positionWindow.FindControl<TextBlock>("ChartSourceText");
        var chartSourceButton = positionWindow.FindControl<Button>("ChangeChartSourceText");
        var ulCoord = positionWindow.FindControl<TextBlock>("ULCoordText");
        var lrCoord = positionWindow.FindControl<TextBlock>("LRCoordText");
        var changeCoordButton = positionWindow.FindControl<Button>("ChangeCoordsButton");
        var previousButton = positionWindow.FindControl<Button>("PreviousButton");
        var nextButton = positionWindow.FindControl<Button>("NextButton");
        var saveButton = positionWindow.FindControl<Button>("SaveButton");
        var newButton = positionWindow.FindControl<Button>("NewButton");
        var addButton = positionWindow.FindControl<Button>("AddButton");
        var closeButton = positionWindow.FindControl<Button>("CloseButton");
        if (nameText == null || chartSource == null || chartSourceButton == null || ulCoord == null || lrCoord == null || changeCoordButton == null || previousButton == null || closeButton == null || nextButton == null || saveButton == null
        || newButton == null || addButton == null)
        {
            return;
        }
        showSource();
        updateCoords();
        showName();

        void showName()
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null && vm.ActiveWindow.Document.Chart.ChartsSources != null)
            {
                nameText.Text = vm.ActiveWindow.Document.Chart.Name;
            }
        }

        void showSource()
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null && vm.ActiveWindow.Document.Chart.ChartsSources != null && vm.ActiveWindow.Document.Chart.ChartsSources.Length >= 1 && vm.ActiveWindow.Document.Chart.ChartsSources[0] != null)
            {
                chartSource.Text = vm.ActiveWindow.Document.Chart.ChartsSources[0];
            }
            else
                chartSource.Text = "SeaMapperDefault";
        }

        void updateCoords()
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                ulCoord.Text = vm.ActiveWindow.Document.Chart.UL.ToString();
                lrCoord.Text = vm.ActiveWindow.Document.Chart.LR.ToString();
            }
        }

        nameText.TextChanged += (s, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                vm.ActiveWindow.Document.Chart.Name = nameText.Text;
            }
        };

        chartSourceButton.Click += async (s, e) =>
        {
            var filesService = App.Current?.Services?.GetService<IFilesService>();
            if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

            var file = await filesService.OpenFileAsync(Lang.Resources.OpenChartImage, ["*.png", "*.jpg", "*.jpeg", "*.gif", "*.bmp", "*.webp"], Lang.Resources.Image, false);

            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null && file is not null)
            {
                if (vm.ActiveWindow.Document.Chart.ChangeSource(file.Path.LocalPath)) {
                    Debug.WriteLine("Changed source succesfully");
                    showSource();
                }
            }
            else
            {
                Debug.WriteLine("Changed source unsuccesfully");
                chartSource.Text = "Couldn't load file, showing SeaMapperDefault";
            }
        };

        changeCoordButton.Click += async (s, e) =>
        {
            GenerateCoords.Show(positionWindow, vm);
            Debug.WriteLine(vm.ActiveWindow!.Document!.Chart.Coordinates[0]);
            Debug.WriteLine(vm.ActiveWindow.Document.Chart.Coordinates[1]);
            updateCoords();
        };

        previousButton.Click += (s, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                var chartP = vm.ActiveWindow.Document.GetChartProject();
                int i = 0;
                if (chartP == null)
                    return;
                foreach (var chart in chartP.Charts)
                {
                    if (chart == vm.ActiveWindow.Document.Chart)
                    {
                        break;
                    }
                    i++;
                }

                i--;

                if (i < 0)
                    i = chartP.Charts.Count - 1;

                Debug.WriteLine(i);
                vm.ActiveWindow.Document.ChangeChart(i);
            }
            showName();
            showSource();
            updateCoords();
        };

        nextButton.Click += (s, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                var chartP = vm.ActiveWindow.Document.GetChartProject();
                int i = 0;
                if (chartP == null)
                    return;
                foreach (var chart in chartP.Charts)
                {
                    if (chart == vm.ActiveWindow.Document.Chart)
                    {
                        break;
                    }
                    i++;
                }

                i++;

                if (i >= chartP.Charts.Count)
                    i = 0;

                Debug.WriteLine(i);
                vm.ActiveWindow.Document.ChangeChart(i);
            }
            showName();
            showSource();
            updateCoords();
        };

        saveButton.Click += async (s, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                var chartP = vm.ActiveWindow.Document.GetChartProject();

                if (chartP == null)
                    return;

                var filesService = App.Current?.Services?.GetService<IFilesService>();
                if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

                var file = await filesService.SaveFileAsync(Lang.Resources.SaveProject, Lang.Resources.SeaMapperChart, ["*.smd"], Lang.Resources.Chart);
                if (file is null) return;
                chartP.SaveProject(file.Path.LocalPath);
            }
        };

        newButton.Click += (sender, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                using (Stream? s = vm.ActiveWindow.Document.GetType().Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperDefault.png"))
                {
                    if (s != null)
                    {
                        List<Chart> starterChart = new();
                        Point[] points = { new Point(0, 0), new Point(2000, 2000) };
                        Coordinate[] coordinates = { new Coordinate(90, 0), new Coordinate(0, 180) };

                        starterChart.Add(new Chart(coordinates[0], coordinates[1], new Bitmap(s), points, coordinates));
                        vm.ActiveWindow.Document.ChangeChartProject(new ChartProject(starterChart, null));
                        vm.ActiveWindow.Document.RecalculateScale();
                        vm.ActiveWindow.Document.ChangeChart(0);
                        showName();
                        showSource();
                        updateCoords();
                    }
                    else
                        throw new NotSupportedException("Application not compiled with requiered resource: SeaMapperDefault.png");
                }
            }
        };

        addButton.Click += (sender, e) =>
        {
            if (vm.ActiveWindow != null && vm.ActiveWindow.Document != null)
            {
                using (Stream? s = vm.ActiveWindow.Document.GetType().Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperDefault.png"))
                {
                    if (s != null)
                    {
                        Chart starterChart;
                        Point[] points = { new Point(0, 0), new Point(2000, 2000) };
                        Coordinate[] coordinates = { new Coordinate(90, 0), new Coordinate(0, 180) };

                        starterChart = new Chart(coordinates[0], coordinates[1], new Bitmap(s), points, coordinates);
                        vm.ActiveWindow.Document.AddChart(starterChart);
                        vm.ActiveWindow.Document.RecalculateScale();
                        ChartProject? chartP = vm.ActiveWindow.Document.GetChartProject();
                        if (chartP != null)
                        {
                            vm.ActiveWindow.Document.ChangeChart(chartP.Charts.Count - 1);
                        }
                        showName();
                        showSource();
                        updateCoords();
                    }
                    else
                        throw new NotSupportedException("Application not compiled with requiered resource: SeaMapperDefault.png");
                }
            }
        };

        closeButton.Click += (s, e) =>
        {
            positionWindow.Close();
        };

        if (parent != null)
            positionWindow.Show(parent);
        else positionWindow.Show();
    }
}
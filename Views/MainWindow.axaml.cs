using Avalonia.Controls;
using System.IO;
using Avalonia.Media.Imaging;
using System.Diagnostics;
using SeaMapper2.ViewModels;
using System.Net.WebSockets;
using SeaMapper2.Model;
using System;
using Avalonia.Interactivity;
using System.Threading.Tasks;
using SeaMapper2.Document;

namespace SeaMapper2.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Stream? s = this.GetType().Assembly.GetManifestResourceStream("SeaMapper2.res.Document64.png");
        // if (s != null)
        // {
        //     NewButton.Source = new Bitmap(s);
        // }
        this.Loaded += OnLoaded;
    }

    async Task LoadChartWindow(object sender, ChartProject? chartProject)
    {
        if (chartProject != null)
        {
            int i = await Document.LoadChartWindow.Show(this, chartProject);
            if (DataContext is MainWindowViewModel vm)
                vm.ChangeChart(i);
        }
    }
    async void OnLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.LoadChart += (sender, chartProject) => { _ = LoadChartWindow(sender, chartProject); };
            vm.LoadRoutePlanner += (sender, ViewModel) => { RoutePlanner.Show(this, ViewModel); };
            vm.ShowCompass += (s, vm) => { res.CompassWindow.Show(this, vm); };
            vm.PositionUpdate += (s, vm) => { PositionUpdateWindow.Show(this, vm); };
            vm.SetupMap += (s, vm) => { CreateChartProject.Show(this, vm); };
            res.CompassWindow.Show(this, vm);

            vm.ShowNavigation += (s, vm, window) =>
            {
                switch (window)
                {
                    case "Ovrigt":
                        Ovrigt.Show(this, vm);
                        break;
                    case "Vajning":
                        Vajning.Show(this, vm);
                        break;
                    case "Farled":
                        Farled.Show(this, vm);
                        break;
                    case "Hinder":
                        Hinder.Show(this, vm);
                        break;
                    
                }
            };
        }
    }

}
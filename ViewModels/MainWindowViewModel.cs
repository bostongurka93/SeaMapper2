using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Threading;
using SeaMapper2.MDI;
using SeaMapper2.Document;
using SeaMapper2.Model;
using Avalonia.Media.Imaging;
using System.IO;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using SeaMapper2.res.Services;
using Avalonia;

namespace SeaMapper2.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    // public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<MDIWindow> Windows { get; } = new ObservableCollection<MDIWindow>();

    public event LoadChartEvent? LoadChart;
    public delegate void LoadChartEvent(object sender, ChartProject? chartProject);

    // Dessa två eventen är samma men men
    public event RoutePlannerEvent? LoadRoutePlanner;
    public delegate void RoutePlannerEvent(object sender, MainWindowViewModel viewModel);

    public event ShowCompassEvent? ShowCompass;
    public delegate void ShowCompassEvent(object sender, MainWindowViewModel viewModel);

    public event ShowCompassEvent? PositionUpdate;

    public event ShowCompassEvent? SetupMap;

    public event ShowNavigationEvent? ShowNavigation;
    public delegate void ShowNavigationEvent(object sender, MainWindowViewModel viewModel, string window);

    public MainWindowViewModel()
    {
        _theme = "Light";
        _isMDI = true;
        _isSDI = false;
        _isTabbed = false;
        _isLight = false;
        _isDark = true;
        _now = DateTime.Now;
        DispatcherTimer timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += new EventHandler(TimerTick);
        timer.Start();
        New();
    }

    void MinimizeWindow()
    {
        var minimized = Windows
        .Where(w => w.IsMinimized)
        .OrderBy(w => w.ZIndex)
        .ToList();

        double x = 0;
        double y = ViewportHeight - 37; // -10 for gap

        foreach (var window in minimized)
        {
            window.MiniX = x;
            window.MiniY = y;

            x += 234; // +5 for gap
        }
    }

    void ActivateWindow(MDIWindow activeWindow)
    {
        int biggestZIndex = 0;

        foreach (MDIWindow window in Windows)
        {
            if (window.IsActive)
                window.IsActive = false;
            if (window.ZIndex >= biggestZIndex)
                biggestZIndex = window.ZIndex + 1;
        }
        activeWindow.ZIndex = biggestZIndex;
        activeWindow.IsActive = true;
    }

    private bool _tileWindowsV;
    public bool TileWindowsV
    {
        get => _tileWindowsV;
        set
        {
            if (_tileWindowsV == value) return;
            _tileWindowsV = value;
            OnPropertyChanged();
        }
    }

    private bool _isMDI;
    public bool IsMDI
    {
        get => _isMDI;
        set
        {
            if (_isMDI == value) return;
            _isMDI = value;
            OnPropertyChanged();
        }
    }

    private bool _isSDI;
    public bool IsSDI
    {
        get => _isSDI;
        set
        {
            if (_isSDI == value) return;
            _isSDI = value;
            OnPropertyChanged();
        }
    }

    private bool _isTabbed;
    public bool IsTabbed
    {
        get => _isTabbed;
        set
        {
            if (_isTabbed == value) return;
            _isTabbed = value;
            OnPropertyChanged();
        }
    }

    private bool _isLight;
    public bool IsLight
    {
        get => _isLight;
        set
        {
            if (_isLight == value) return;
            _isLight = value;
            OnPropertyChanged();
        }
    }

    private bool _isDark;
    public bool IsDark
    {
        get => _isDark;
        set
        {
            if (_isDark == value) return;
            _isDark = value;
            OnPropertyChanged();
        }
    }


    private string _theme;
    public string Theme
    {
        get => _theme;
        set
        {
            if (value != _theme)
            {
                _theme = value;
                OnPropertyChanged();
            }
        }
    }

    private bool _tileWindowsH;
    public bool TileWindowsH
    {
        get => _tileWindowsH;
        set
        {
            if (_tileWindowsH == value) return;
            _tileWindowsH = value;
            OnPropertyChanged();
        }
    }

    private double _canvasMinWidth = 100;
    public double CanvasMinWidth
    {
        get => _canvasMinWidth;
        set
        {
            if (_canvasMinWidth == value) return;
            _canvasMinWidth = value;
            OnPropertyChanged();
        }
    }

    private double _canvasMinHeigt;
    public double CanvasMinHeight
    {
        get => _canvasMinHeigt;
        set
        {
            if (_canvasMinHeigt == value) return;
            _canvasMinHeigt = value;
            OnPropertyChanged();
        }
    }

    private double _viewportWidth;
    public double ViewportWidth
    {
        get => _viewportWidth;
        set
        {
            if (_viewportWidth == value) return;
            _viewportWidth = value;
            OnPropertyChanged();
            RecalculateCanvas();
        }
    }

    private double _viewportHeigt;
    public double ViewportHeight
    {
        get => _viewportHeigt;
        set
        {
            if (_viewportHeigt == value) return;
            _viewportHeigt = value;
            OnPropertyChanged();
            RecalculateCanvas();
        }
    }

    private void RecalculateCanvas()
    {
        if (!double.IsNaN(ViewportWidth))
        {
            CanvasMinWidth = Math.Max(
                ViewportWidth,
                Math.Max(Windows.Any() ? Windows.Max(w => w.X + w.Width) : 0, Windows.Any() ? Windows.Max(w => w.MiniX + 250) : 0)
            );
        }
        else
            CanvasMinWidth = Math.Max(Windows.Any() ? Windows.Max(w => w.X + w.Width) : 0, Windows.Any() ? Windows.Max(w => w.MiniX + 234) : 0);

        if (!double.IsNaN(ViewportHeight))
        {
            CanvasMinHeight = Math.Max(
                ViewportHeight,
                Math.Max(Windows.Any() ? Windows.Max(w => w.Y + w.Height) : 0, Windows.Any() ? Windows.Max(w => w.MiniY + 37) : 0)
            );
        }
        else
            CanvasMinHeight = Math.Max(Windows.Any() ? Windows.Max(w => w.Y + w.Height) : 0, Windows.Any() ? Windows.Max(w => w.MiniY + 60) : 0);
    }

    void OnWindowCloseRequest(MDIWindow window)
    {
        Windows.Remove(window);
    }

    public void ChangeChart(int i)
    {
        foreach (MDIWindow w in Windows)
        {
            if (w.IsActive && w.Document != null)
            {
                w.Document.ChangeChart(i);
            }
        }
    }

    private MDIWindow? _activeWindow;
    public MDIWindow? ActiveWindow
    {
        get => _activeWindow;
        set
        {
            if (_activeWindow != value)
            {
                if (_activeWindow != null)
                    _activeWindow.IsActive = false;

                _activeWindow = value;

                if (_activeWindow != null)
                    _activeWindow.IsActive = true;
            }
        }
    }

    void OnWindowChanged(MDIWindow activeWindow)
    {
        if (activeWindow.IsMaximized)
        {
            foreach (MDIWindow window in Windows)
            {
                if (window.IsMaximized && window != activeWindow)
                    window.IsMaximized = false;
            }
        }
        RecalculateCanvas();
    }

    private DateTime _now;
    public DateTime CurrentDateTime
    {
        get { return _now; }
        private set
        {
            if (_now != value)
            {
                _now = value;
                OnPropertyChanged();
            }
        }
    }

    private string _coords = "00° 00,000'N 00° 00,000'E";
    public string Coords
    {
        get => _coords;
        set
        {
            if (_coords == value) return;
            _coords = value;
            OnPropertyChanged();
        }
    }

    private string _angle = "000";
    public string Angle
    {
        get => _angle;
        set
        {
            if (_angle == value) return;
            _angle = value;
            OnPropertyChanged();
        }
    }

    private int _angleInt = 0;

    public int AngleInt
    {
        get => _angleInt;
        set
        {
            if (_angleInt == value) return;
            _angleInt = value;
            OnPropertyChanged();
        }
    }

    void GetCoords(object sender, string coords, double angle)
    {
        Coords = coords;
        Angle = angle.ToString("000");
        AngleInt = (int)Math.Round(angle, 0);
    }

    void TimerTick(object? sender, EventArgs e)
    {
        CurrentDateTime = DateTime.Now;
        Random random = new Random();
    }

    // protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    // {
    //     PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    // }

    public void New()
    {
        ChartDocument doc = new ChartDocument { };
        MDIWindow window = new MDIWindow
        {
            Document = doc,
            Title = Lang.Resources.Document,
            IsMaximized = true
        };
        using (Stream? s = typeof(ChartDocument).Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperIcon64.png"))
        {
            if (s != null)
            {
                Bitmap icon = new Bitmap(s);
                window.Icon = icon;
            }
        }

        doc.SendCoords += GetCoords;
        doc.LoadChart += (sender, chartProject) =>
        {
            LoadChart?.Invoke(sender, chartProject);
        };

        foreach (MDIWindow w in Windows)
        {
            w.IsMaximized = false;
        }

        Windows.Add(window);
        ActiveWindow = window;
        OnPropertyChanged();
        window.RequestClose += (window) => { OnWindowCloseRequest((MDIWindow)window); };
        window.LayoutChanged += (window) => { OnWindowChanged((MDIWindow)window); };
        window.ActivateWindow += (window) => { ActivateWindow((MDIWindow)window); };
        window.MinimizeWindow += (window) => { MinimizeWindow(); };
        ActivateWindow(window);
    }

    public void LoadChartCommand()
    {
        ChartProject? chartProject = null;
        foreach (MDIWindow w in Windows)
        {
            if (w.IsActive && w.Document != null)
            {
                chartProject = w.Document.GetChartProject();
            }
        }
        if (chartProject == null)
            return;

        LoadChart?.Invoke(this, chartProject);
    }

    public void PositionUpdateCommand()
    {
        PositionUpdate?.Invoke(this, this);
    }

    public bool CanNew()
    {
        return true;
    }

    [RelayCommand]
    private async Task Open(CancellationToken token)
    {
        ErrorMessages?.Clear();
        try
        {
            var filesService = App.Current?.Services?.GetService<IFilesService>();
            if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

            var file = await filesService.OpenFileAsync(Lang.Resources.OpenChartFile, ["*.smd"], Lang.Resources.SeaMapperChart, false);
            if (file is null) return;

            ChartProject project;
            try
            {
                project = ChartProject.OpenProject(file.Path.LocalPath);
            }
            catch (Exception e)
            {
                ErrorMessages?.Add(e.Message);
                return;
            }

            foreach (MDIWindow window in Windows)
            {
                if (window.IsActive)
                {
                    if (window.Document == null)
                        return;
                    window.Document.LoadProject(project);
                }
            }
        }
        catch (Exception e)
        {
            ErrorMessages?.Add(e.Message);
            return;
        }
    }

    public bool CanContents()
    {
        return true;
    }

    public void ArrIcon()
    {
        MinimizeWindow();
    }

    public bool CanArrIcon()
    {
        return true;
    }

    public void TileV()
    {
        var windows = Windows.Where(w => !w.IsMinimized).ToList();

        double widthPerWindow = ViewportWidth / windows.Count;
        for (int i = 0; i < windows.Count; i++)
        {
            var w = windows[i];
            w.X = i * widthPerWindow;
            w.Y = 0;
            w.Width = widthPerWindow;
            w.Height = ViewportHeight;
        }
    }

    public bool CanTileV()
    {
        return true;
    }

    public void TileH()
    {
        var windows = Windows.Where(w => !w.IsMinimized).ToList();

        double HeightPerWindow = ViewportHeight / windows.Count;
        for (int i = 0; i < windows.Count; i++)
        {
            var w = windows[i];
            w.X = 0;
            w.Y = i * HeightPerWindow;
            w.Width = ViewportWidth;
            w.Height = HeightPerWindow;
        }
    }

    public bool CanTileH()
    {
        return true;
    }

    public void Cascade()
    {
        var windows = Windows.Where(w => !w.IsMinimized).ToList();

        for (int i = 0; i < windows.Count; i++)
        {
            var w = windows[i];
            w.X = i * 40;
            w.Y = i * 40;
            w.Width = ViewportWidth * 0.6;
            w.Height = ViewportHeight * 0.6;
        }
    }

    public bool CanCascade()
    {
        return true;
    }

    public void Ovrigt()
    {
        ShowNavigation?.Invoke(this, this, "Ovrigt");
    }

    public bool CanOvrigt()
    {
        return true;
    }

    public void Vajning()
    {
        ShowNavigation?.Invoke(this, this, "Vajning");
    }

    public bool CanVajning()
    {
        return true;
    }

    public void Farled()
    {
        ShowNavigation?.Invoke(this, this, "Farled");
    }

    public bool CanFarled()
    {
        return true;
    }

    public void Hinder()
    {
        ShowNavigation?.Invoke(this, this, "Hinder");
    }

    public bool CanHinder()
    {
        return true;
    }
    public void Setup()
    {
        SetupMap?.Invoke(this, this);
    }

    public bool CanSetup()
    {
        return true;
    }

    public void Compass()
    {
        ShowCompass?.Invoke(this, this);
    }

    public bool CanCompass()
    {
        return true;
    }

    public void RoutePlanner()
    {
        LoadRoutePlanner?.Invoke(this, this);
    }

    public bool CanRoutePlanner()
    {
        return true;
    }

    public void Exit()
    {
        var windows = Windows.ToList();
        bool CanClose = true;
        foreach (MDIWindow window in windows)
        {
            if (window.Document != null)
            {
                if (window.Document == null)
                    continue;
                if (window.Document.CanClose == false)
                {
                    CanClose = false;
                    continue;
                }
                Windows.Remove(window);
            }
        }

        if (CanClose)
        {
            //Nog inte rätt sätt men men
            Environment.Exit(0);
        }
    }

    public bool CanExit()
    {
        return true;
    }


    public void MDIView()
    {
        IsMDI = true;
        IsTabbed = false;
    }

    public bool CanMDIView()
    {
        return true;
    }

    public void TabbedView()
    {
        IsMDI = false;
        IsTabbed = true;
    }
    public bool CanTabbedView()
    {
        return true;
    }
    public void Light()
    {
        _isDark = false;
        _isLight = true;
        Theme = "Light";
        OnPropertyChanged();
    }
    public bool CanLight()
    {
        return true;
    }
    public void Dark()
    {
        _isLight = false;
        _isDark = true;
        Theme = "Dark";
        OnPropertyChanged();
    }
    public void Fullscreen()
    {

    }
}

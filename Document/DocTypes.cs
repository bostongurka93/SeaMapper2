using SeaMapper2.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using System.Diagnostics;
using System.Collections.ObjectModel;
using System;
using System.IO;
using Avalonia.Media.Imaging;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using SeaMapper2.res;
using CommunityToolkit.Mvvm.Input;

namespace SeaMapper2.Document
{
    internal class DocTypes
    {

    }

    public class Route : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        ObservableCollection<WayPoint> _waypoints = new ObservableCollection<WayPoint>();
        public ObservableCollection<WayPoint> Waypoints
        {
            get => _waypoints;
            set
            {
                if (value != _waypoints)
                {
                    _waypoints = value;
                    OnPropertyChanged();
                }
            }
        }
        ObservableCollection<NavLine> _navLines = new ObservableCollection<NavLine>();
        public ObservableCollection<NavLine> NavLines
        {
            get => _navLines;
            set
            {
                if (value != _navLines)
                {
                    _navLines = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _name = "Route";
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? Path;
        public bool Saved = true;

        List<ObservableCollection<WayPoint>> HistoryWPS { get; set; } = new List<ObservableCollection<WayPoint>>();
        List<ObservableCollection<NavLine>> HistoryNVLS { get; set; } = new List<ObservableCollection<NavLine>>();
        List<string> HistoryNames { get; set; } = new List<string>();

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            Saved = false;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void LoadRoute(string path)
        {
            using (var stream = File.Open(path, FileMode.Open))
            {
                using (var reader = new BinaryReader(stream, Encoding.UTF8, false))
                {
                    int ver = reader.ReadInt32();
                    if (ver != 1)
                        throw new Exception("Can't read this file version");

                    string name = reader.ReadString();
                    int wpCount = reader.ReadInt32();

                    ObservableCollection<WayPoint> wps = new ObservableCollection<WayPoint>();
                    ObservableCollection<NavLine> nls = new ObservableCollection<NavLine>();
                    WayPoint lastWp = new WayPoint(0, 0);

                    for (int i = 0; i < wpCount; i++)
                    {
                        wps.Add(new WayPoint(reader.ReadDouble(), reader.ReadDouble()));
                        if (i == 0)
                        {
                            continue;
                        }
                        // lowkey vet inte vrf detta behövs
                        // någonting är mkt fel, men det funkar :)
                        if (i == 1)
                        {
                            lastWp = wps[i];
                            continue;
                        }
                        Debug.WriteLine(i);
                        nls.Add(new NavLine(lastWp, wps[i]));
                        lastWp = wps[i];
                    }

                    this.Name = name;
                    this.Path = path;
                    this.Waypoints = wps;
                    this.NavLines = nls;
                    this.Saved = true;

                    HistoryWPS.Clear();
                    HistoryNVLS.Clear();
                    HistoryNames.Clear();
                    HistoryIndex = -1;
                    Saved = true;

                    // Spara startläget i historiken direkt
                    AddUndo();
                    Saved = true;
                }
            }
        }

        int HistoryIndex = -1;

        public void AddUndo()
            // Vrf mkt kommentarer? - Jo, AI, jag rör inte detta det fungerar just nu
        {
            // 1. Om vi har gjort "Undo" och sedan gör en ny ändring, 
            // måste vi radera "framtiden" (Redo-stegen) innan vi lägger till det nya steget.
            if (HistoryIndex < HistoryWPS.Count - 1)
            {
                int itemsToRemove = HistoryWPS.Count - 1 - HistoryIndex;
                HistoryWPS.RemoveRange(HistoryIndex + 1, itemsToRemove);
                HistoryNVLS.RemoveRange(HistoryIndex + 1, itemsToRemove);
                HistoryNames.RemoveRange(HistoryIndex + 1, itemsToRemove);
            }

            // 2. Skapa KOPIOR av listorna, spara inte in referensen!
            HistoryWPS.Add(new ObservableCollection<WayPoint>(Waypoints));
            HistoryNVLS.Add(new ObservableCollection<NavLine>(NavLines));
            HistoryNames.Add(Name);

            HistoryIndex = HistoryWPS.Count - 1;
            Saved = false;
        }

        public void Undo()
        {
            // Om index är större än 0 har vi något att ångra tillbaka till
            if (HistoryIndex > 0)
            {
                HistoryIndex--;
                // Skapa nya listor utifrån historiken så vi inte råkar modifiera historik-listan i UI:t
                Waypoints = new ObservableCollection<WayPoint>(HistoryWPS[HistoryIndex]);
                NavLines = new ObservableCollection<NavLine>(HistoryNVLS[HistoryIndex]);
                Name = HistoryNames[HistoryIndex];
            }
        }

        public void Redo()
        {
            // Om index är mindre än sista elementet i listan kan vi gå framåt
            if (HistoryIndex < HistoryWPS.Count - 1)
            {
                HistoryIndex++;
                Waypoints = new ObservableCollection<WayPoint>(HistoryWPS[HistoryIndex]);
                NavLines = new ObservableCollection<NavLine>(HistoryNVLS[HistoryIndex]);
                Name = HistoryNames[HistoryIndex];
            }
        }

        public void SaveRoute(string path)
        {
            if (Waypoints.Count <= 1)
                throw new Exception("Can't save file with 1 waypoint");
            using (var stream = File.Open(path, FileMode.Create))
            {
                using (var writer = new BinaryWriter(stream, Encoding.UTF8, false))
                {
                    writer.Write(1);
                    writer.Write(Name);
                    writer.Write(Waypoints.Count);
                    foreach (WayPoint wp in Waypoints)
                    {
                        writer.Write(wp.X);
                        writer.Write(wp.Y);
                    }
                }
            }
            Saved = true;
        }

        public string ToList(double coordRatio, Coordinate UL)
        {
            string list = string.Empty;
            list += Name + Environment.NewLine + Lang.Resources.RouteDist + " " + GetDistance(coordRatio).ToString("0") + "M" + Environment.NewLine;
            foreach (WayPoint wp in Waypoints)
            {
                Coordinate c = new Coordinate(UL.N + (decimal)(wp.Y * coordRatio), UL.E + (decimal)(wp.X * coordRatio));
                list += Environment.NewLine + c.ToString();
            }

            return list;
        }

        public double GetDistance(double coordRatio)
        {
            double distance = 0;
            for (int i = 1; i < Waypoints.Count; i++)
            {
                distance += WayPoint.Distance(Waypoints[i - 1], Waypoints[i]) * (double)coordRatio;
            }
            return distance;
        }

    }

    public class MDIContent : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;
        private string? _text;

        public MDIContent()
        {

        }

        public bool CanClose
        {
            get => _canClose();
        }
        public string? Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        bool _canClose()
        {
            // MessageBoxResult result = MessageBox.Show("Do you want to close this window?", "Close confirmation", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.No);

            // if (result == MessageBoxResult.Yes)
            //     return true;
            // return false;
            return true;
        }
    }

    public class ChartPoint : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ChartPoint()
        {
            _position = new Point(0, 0);
        }

        Point _position;
        public Point Position
        {
            get => _position;
            set
            {
                if (value != _position)
                {
                    _position = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class NavLine : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public NavLine(WayPoint pos1, WayPoint pos2)
        {
            _point1 = pos1;
            _point2 = pos2;
        }

        WayPoint _point1;
        public WayPoint Point1
        {
            get => _point1;
            set
            {
                if (_point1 != value)
                {
                    _point1 = value;
                    OnPropertyChanged();
                }
            }
        }

        WayPoint _point2;
        public WayPoint Point2
        {
            get => _point2;
            set
            {
                if (_point2 != value)
                {
                    _point2 = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class WayPoint : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public WayPoint(double X, double Y)
        {
            _x = X;
            _y = Y;
        }

        double _x;
        public double X
        {
            get => _x;
            set
            {
                if (_x != value)
                {
                    _x = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(AsPoint));
                }
            }
        }

        double _y;
        public double Y
        {
            get => _y;
            set
            {
                if (_y != value)
                {
                    _y = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(AsPoint));
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Point AsPoint
        {
            get
            {
                return new Point(_x, _y);
            }
        }

        public static double Distance(WayPoint waypoint1, WayPoint waypoint2)
        {
            return Math.Sqrt((waypoint1.X - waypoint2.X) * (waypoint1.X - waypoint2.X) + (waypoint1.Y - waypoint2.Y) * (waypoint1.Y - waypoint2.Y));
        }
    }

    public class ChartDocument : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public event SendCoordsEvent? SendCoords;
        public delegate void SendCoordsEvent(object sender, string coords, double angle);

        public event LoadChartEvent? LoadChart;
        public delegate void LoadChartEvent(object sender, ChartProject? chartProject);

        public Route RouteFile { get; } = new Route();

        public ChartDocument()
        {
            _scrollToClick = true;

            _clickPoint = new WayPoint(_canvasWidth / 2, _canvasHeight / 2);
            RouteFile.Waypoints.Add(_clickPoint);
            _route = false;
            _scale = 1;

            using (Stream? s = this.GetType().Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperDefault.png"))
            {
                if (s != null)
                {
                    Point[] points = { new Point(0, 0), new Point(2000, 2000) };
                    Coordinate[] coordinates = { new Coordinate(90, 0), new Coordinate(0, 180) };
                    _chart = new Chart(coordinates[0], coordinates[1], new Bitmap(s), points, coordinates);
                }
                else
                    throw new NotSupportedException("Application not compiled with requiered resource: SeaMapperDefault.png");

                _canvasHeight = _chart.Points[1].Y;
                _canvasWidth = _chart.Points[1].X;
            }
        }

        public void RecalculateScale()
        {
            if (Scale != null)
            {
                _canvasHeight = _chart.Points[1].Y / (double)Scale;
                _canvasWidth = _chart.Points[1].X / (double)Scale;
            }
        }
        private double? _scale;
        public double? Scale
        {
            get => _scale;
            set
            {
                if (_scale != value)
                {
                    _scale = value;
                    OnPropertyChanged();
                }
            }
        }

        public void LoadRoute(Route r)
        {

        }

        private string _name = Lang.Resources.Greeting;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        private ChartProject? _chartProject;

        public ChartProject? GetChartProject()
        {
            return _chartProject;
        }

        public void ChangeChartProject(ChartProject p)
        {
            _chartProject = p;
        }

        public void AddChart(Chart c)
        {
            if (_chartProject == null)
                return;
            _chartProject.Charts.Add(c);
        }

        public void LoadProject(ChartProject project)
        {
            _chartProject = project;
            Chart = _chartProject.Charts[0];
        }

        public void ChangeChart(int i)
        {
            if (_chartProject != null)
            {
                Chart = _chartProject.Charts[i];
                CanvasHeight = Chart.Points[1].Y;
                CanvasWidth = Chart.Points[1].X;
            }
        }

        private Chart _chart;
        public Chart Chart
        {
            get => _chart;
            set
            {
                if (_chart != value)
                {
                    _chart = value;
                    //OnChartClick();
                    OnPropertyChanged();
                }
            }
        }

        private bool _scrollToClick;
        public bool ScrollToClick
        {
            get => _scrollToClick;
            set
            {
                if (_scrollToClick != value)
                {
                    _scrollToClick = value;
                    OnChartClick();
                    OnPropertyChanged();

                }
            }
        }

        private WayPoint _clickPoint;
        public WayPoint ClickPos
        {
            get => _clickPoint;
            set
            {
                if (_clickPoint != value)
                {
                    _clickPoint = value;
                    OnChartClick();
                    OnPropertyChanged();
                }
            }
        }

        private Point _position;
        public Point Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    _position = value;
                    decimal heightOffset = (Chart.LR.N - Chart.UL.N) / (decimal)CanvasHeight;
                    decimal widthOffset = (Chart.LR.E - Chart.UL.E) / (decimal)CanvasWidth;

                    double dx = _position.X - ClickPos.X;
                    double dy = ClickPos.Y - _position.Y;

                    double angle = Math.Atan2(dx, dy) * (180 / Math.PI);

                    if (angle < 0)
                        angle += 360;

                    string coords = new Coordinate(Chart.UL.N + (decimal)_position.Y * heightOffset, Chart.UL.E + (decimal)_position.X * widthOffset).ToString();
                    SendCoords?.Invoke(this, coords, angle);
                }
            }
        }

        private bool _route;
        public bool Route
        {
            get => _route;
            set
            {
                if (_route != value)
                {
                    _route = value;
                    OnChartClick();
                    OnPropertyChanged();
                }
            }
        }

        private string _ng = "0";
        public string NG
        {
            get => _ng;
            set
            {
                if (_ng != value)
                {
                    _ng = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _nm = "0";
        public string NM
        {
            get => _nm;
            set
            {
                if (_nm != value)
                {
                    _nm = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _nth = "0";
        public string NTh
        {
            get => _nth;
            set
            {
                if (_nth != value)
                {
                    _nth = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _eg = "0";
        public string EG
        {
            get => _eg;
            set
            {
                if (_eg != value)
                {
                    _eg = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _em = "0";
        public string EM
        {
            get => _em;
            set
            {
                if (_em != value)
                {
                    _em = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _eth = "0";
        public string ETh
        {
            get => _eth;
            set
            {
                if (_eth != value)
                {
                    _eth = value;
                    OnPropertyChanged();
                }
            }
        }

        void OnChartClick()
        {
            if (_route)
            {
                RouteFile.Waypoints.Add(_clickPoint);

                NavLine line = new NavLine(RouteFile.Waypoints[RouteFile.Waypoints.Count - 2], RouteFile.Waypoints[RouteFile.Waypoints.Count - 1]);
                RouteFile.NavLines.Add(line);
                RouteFile.AddUndo();
            }
            else
                RouteFile.Waypoints[0] = _clickPoint;

            decimal heightOffset = (Chart.LR.N - Chart.UL.N) / (decimal)CanvasHeight;
            decimal widthOffset = (Chart.LR.E - Chart.UL.E) / (decimal)CanvasWidth;

            Coordinate coords = new Coordinate(Chart.UL.N + (decimal)ClickPos.Y * heightOffset, Chart.UL.E + (decimal)ClickPos.X * widthOffset);

            string[] clickCoords = coords.GetStringArr();
            NG = clickCoords[0];
            NM = clickCoords[1];
            NTh = clickCoords[2];

            EG = clickCoords[3];
            EM = clickCoords[4];
            ETh = clickCoords[5];
        }

        private double _canvasWidth;
        public double CanvasWidth
        {
            get => _canvasWidth;
            set { _canvasWidth = value; OnPropertyChanged(); }
        }

        private double _canvasHeight;
        public double CanvasHeight
        {
            get => _canvasHeight;
            set { _canvasHeight = value; OnPropertyChanged(); }
        }

        public bool CanClose
        {
            get => _canClose();
        }

        bool _canClose()
        {
            // MessageBoxResult result = MessageBox.Show("Do you want to close this window?", "Close confirmation", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.No);

            // if (result == MessageBoxResult.Yes)
            //     return true;
            // return false;
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void LoadChartCommand()
        {
            LoadChart?.Invoke(this, _chartProject);
        }

        public void PositionUpdateCommand(Coordinate coord)
        {
            Debug.WriteLine(coord);
            decimal hOff = (Chart.LR.N - Chart.UL.N) / (decimal)CanvasHeight;
            decimal wOff = (Chart.LR.E - Chart.UL.E) / (decimal)CanvasWidth;

            double pixelY = Decimal.ToDouble((coord.N - Chart.UL.N) / hOff);
            double pixelX = Decimal.ToDouble((coord.E - Chart.UL.E) / wOff);

            ClickPos = new WayPoint(pixelX, pixelY);

        }
    }
}

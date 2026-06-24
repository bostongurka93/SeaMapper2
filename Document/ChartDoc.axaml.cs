using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using System;
using System.Diagnostics;
using SeaMapper2.Document;
using System.Net.WebSockets;
using SeaMapper2.Model;

namespace SeaMapper2.Document;

public partial class ChartDoc : UserControl
{
    
    private bool _isPanning;
    private Point _lastPanPoint;
    private ScaleTransform _zoomTransform = new ScaleTransform();


    public ChartDoc()
    {
        InitializeComponent();
        zoomHost.RenderTransformOrigin = new RelativePoint(0, 0, RelativeUnit.Relative);
        zoomHost.LayoutTransform = _zoomTransform;

        // Viktigt: Lyssna på när kontrollen laddas för att få rätt DPI
        this.AttachedToVisualTree += (s, e) => UpdatePixelPerfectSize();
    }

    private void UpdatePixelPerfectSize()
    {
        if (DataContext is ChartDocument vm)
        {
            // Hämta skärmens skalning (t.ex. 1.25 för 125%)
            // double scaling = VisualRoot?.RenderScaling ?? 1.0;

            // Sätt canvasens storlek så att den motsvarar EXAKT pixelmåtten i bilden
            // genom att kompensera för skärmens DPI.

            UpdateLayoutWithZoom();
        }
    }

    private void UpdateLayoutWithZoom()
    {
        _zoomTransform.ScaleX = ZoomSlider.Value;
        _zoomTransform.ScaleY = ZoomSlider.Value;
    }

    private void ZoomAt(PointerWheelEventArgs e)
    {
        var mouse = e.GetPosition(Scroller);

        var zoomFactor = e.Delta.Y > 0 ? 1.1 : 0.9;

        var oldZoom = ZoomSlider.Value;
        ZoomSlider.Value *= zoomFactor;
        ZoomSlider.Value = Math.Clamp(ZoomSlider.Value, 0.0001, 1);

        _zoomTransform.ScaleX = ZoomSlider.Value;
        _zoomTransform.ScaleY = ZoomSlider.Value;

        var offset = Scroller.Offset;

        var newOffset = new Vector(
            (offset.X + mouse.X) * (ZoomSlider.Value / oldZoom) - mouse.X,
            (offset.Y + mouse.Y) * (ZoomSlider.Value / oldZoom) - mouse.Y);

        Scroller.Offset = newOffset;

        _zoomTransform.ScaleX = ZoomSlider.Value;
        _zoomTransform.ScaleY = ZoomSlider.Value;

    }

    private void ZoomAt(Point mouse, double oldZoom)
    {
        _zoomTransform.ScaleX = ZoomSlider.Value;
        _zoomTransform.ScaleY = ZoomSlider.Value;

        var offset = Scroller.Offset;

        var newOffset = new Vector(
            (offset.X + mouse.X) * (ZoomSlider.Value / oldZoom) - mouse.X,
            (offset.Y + mouse.Y) * (ZoomSlider.Value / oldZoom) - mouse.Y);

        Scroller.Offset = newOffset;

        _zoomTransform.ScaleX = ZoomSlider.Value;
        _zoomTransform.ScaleY = ZoomSlider.Value;
    }

    private void OnPointerPressed(object sender, PointerPressedEventArgs e)
    {
        var props = e.GetCurrentPoint(this).Properties;

        // Mittenknapp eller dubbel högerklick (om man vill det)
        if (props.IsMiddleButtonPressed || (props.IsRightButtonPressed && e.ClickCount == 2))
        {
            _isPanning = true;
            _lastPanPoint = e.GetPosition(this);

            // Capture gör att vi får events även om musen lämnar fönstret
            e.Pointer.Capture(canvas);
            e.Handled = true;
        }
    }

    private void OnPointerMoved(object sender, PointerEventArgs e)
    {
        if (_isPanning)
        {
            var currentPoint = e.GetPosition(this);
            var delta = currentPoint - _lastPanPoint;

            // Flytta scrollen istället för att flytta bilden
            Scroller.Offset = new Vector(
                Scroller.Offset.X - delta.X,
                Scroller.Offset.Y - delta.Y);

            _lastPanPoint = currentPoint;
        }
        else
        {
            Point point = e.GetPosition((Visual)sender);

            if (point.X > canvas.Width)
                return;
            if (point.Y > canvas.Height)
                return;

            if (DataContext is ChartDocument vm)
            {
                vm.Position = point;
            }
        }
    }

    private void OnPointerReleased(object sender, PointerReleasedEventArgs e)
    {
        if (_isPanning)
        {
            _isPanning = false;
            e.Pointer.Capture(null); // Släpp capture!
        }
        else
        {
            Point point = e.GetPosition((Visual)sender);

            if (point.X > canvas.Width)
                return;
            if (point.Y > canvas.Height)
                return;

            if (DataContext is ChartDocument vm)
            {
                if (e.InitialPressMouseButton == MouseButton.Left)
                    vm.ClickPos = new WayPoint(point.X, point.Y);
            }
        }
    }

    private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {

        var mods = e.KeyModifiers;
        if (mods.HasFlag(KeyModifiers.Control) ||
             mods.HasFlag(KeyModifiers.Meta))
        {
            double zoomFactor = 1;
            if (e.Delta.Y > 0)
            {
                zoomFactor = 1.1;

            }
            else if (e.Delta.Y < 0)
            {
                zoomFactor = 0.9;

            }
            ZoomSlider.Value = Math.Clamp(ZoomSlider.Value * zoomFactor, 0.0001, 1);

        }
        else
        {
            e.Handled = false;
        }
    }

    private void ZoomSlider_ValueChanged(object sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        ZoomAt(new Point(canvas.Width / 2, canvas.Height / 2), e.OldValue);
    }

    void Grid_Loaded1(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is ChartDocument vm)
        {
            // Hämta scaling från fönstret
            var topLevel = TopLevel.GetTopLevel(this);
            Debug.WriteLine(topLevel);
            if (topLevel != null)
            {
                vm.Scale = topLevel.RenderScaling;
                Debug.WriteLine(vm.Scale);
                vm.RecalculateScale();

                // Valfritt: Lyssna på om användaren drar fönstret till en annan skärm
                topLevel.PropertyChanged += (s, args) =>
                {
                    if (args.Property == TopLevel.DesiredSizeProperty)
                    {
                        vm.Scale = topLevel.RenderScaling;
                        Debug.WriteLine(vm.Scale);
                        vm.RecalculateScale();
                    }
                };
            }
        }
    }

    void Thumb_DragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        if (sender is Thumb thumb && thumb.DataContext is WayPoint wp)
        {
            if (wp.X + e.Vector.X < canvas.Width && wp.X + e.Vector.X > 0)
            {
                wp.X += e.Vector.X;
            }

            if (wp.Y + e.Vector.Y < canvas.Height && wp.Y + e.Vector.Y > 0)
            {
                wp.Y += e.Vector.Y;
            }
        }
    }

    void Thumb_DragCompleted(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        // if (DataContext is ChartDocument vm)
        // {
        //     vm.RouteFile.AddUndo();
        // }
    }

    void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs eventArgs)
    {
        var ng = this.FindControl<TextBox>("NG");
        var nm = this.FindControl<TextBox>("NM");
        var nth = this.FindControl<TextBox>("NTh");

        var eg = this.FindControl<TextBox>("EG");
        var em = this.FindControl<TextBox>("EM");
        var eth = this.FindControl<TextBox>("ETh");

        if (ng == null || nm == null || nth == null || eg == null || em == null || eth == null || ng.Text == null || eg.Text == null)
        {
            return;
        }

        if (DataContext is ChartDocument vm)
        {
            try
            {
                // Läs in värdena direkt som tal
                decimal n = decimal.Parse(ng.Text) + (decimal.Parse(nm.Text + "," + nth.Text) / 60m);
                decimal e = decimal.Parse(eg.Text) + (decimal.Parse(em.Text + "," + eth.Text) / 60m);

                vm.PositionUpdateCommand(new Coordinate(n, e));
            }
            catch { return; }
        }
    }
}
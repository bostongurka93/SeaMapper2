using Avalonia.Controls;
using System;
using System.Diagnostics;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia;


namespace SeaMapper2.MDI
{
    /// <summary>
    /// Interaction logic for MDIWindowDefault.xaml
    /// </summary>
    public partial class MDIWindowDefault : UserControl
    {
        const double MinWindowHeight = 53;
        const double MinWindowWidth = 250;


        public MDIWindowDefault()
        {
            InitializeComponent();

            // Vi lägger till en handler för PointerPressed med Tunneling-strategi.
            // Det sista argumentet 'true' betyder att vi vill få eventet 
            // även om en kontroll inuti fönstret redan har markerat eventet som 'Handled'.
            AddHandler(PointerPressedEvent, Grid_MouseButtonDown, RoutingStrategies.Tunnel, true);
        }

        private void ThumbSE_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is  MDIWindow vm)
            {
                vm.Width = Math.Max(MinWindowWidth, vm.Width + e.Vector.X);
                vm.Height = Math.Max(MinWindowHeight, vm.Height + e.Vector.Y);
            }
        }

        private void ThumbSW_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                if (vm.Width - e.Vector.X < MinWindowWidth)
                {
                    if (vm.X + (vm.Width - MinWindowWidth) < 0)
                        return;
                    vm.X = vm.X + (vm.Width - MinWindowWidth);
                }
                else
                {
                    if (vm.X + e.Vector.X < 0)
                        return;
                    vm.X = vm.X + e.Vector.X;
                }
                vm.Width = Math.Max(MinWindowWidth, vm.Width - e.Vector.X);
                vm.Height = Math.Max(MinWindowHeight, vm.Height + e.Vector.Y);
            }
        }

        private void ThumbNE_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                if (vm.Width - e.Vector.X < MinWindowWidth)
                {
                    if (vm.X + (vm.Width - MinWindowWidth) < 0)
                        return;
                    vm.X = vm.X + (vm.Width - MinWindowWidth);
                }
                else
                {
                    if (vm.X + e.Vector.X < 0)
                        return;
                    vm.X = vm.X + e.Vector.X;
                }
                vm.Width = Math.Max(MinWindowWidth, vm.Width - e.Vector.X);
                if (vm.Height - e.Vector.Y < MinWindowHeight)
                {
                    if (vm.Y + (vm.Height - MinWindowHeight) < 0)
                        return;
                    vm.Y = vm.Y + (vm.Height - MinWindowHeight);
                }
                else
                {
                    if (vm.Y + e.Vector.Y < 0)
                        return;
                    vm.Y = vm.Y + e.Vector.Y;
                }
                vm.Height = Math.Max(MinWindowHeight, vm.Height - e.Vector.Y);
            }
        }
        private void ThumbNW_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                vm.Width = Math.Max(110, vm.Width + e.Vector.X);
                if (vm.Height - e.Vector.Y < MinWindowHeight)
                {
                    if (vm.Y + (vm.Height - MinWindowHeight) < 0)
                        return;
                    vm.Y = vm.Y + (vm.Height - MinWindowHeight);
                }
                else
                {
                    if (vm.Y + e.Vector.Y < 0)
                        return;
                    vm.Y = vm.Y + e.Vector.Y;
                }
                vm.Height = Math.Max(MinWindowHeight, vm.Height - e.Vector.Y);
            }
        }


        private void ThumbS_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                vm.Height = Math.Max(28, vm.Height + e.Vector.Y);
            }
        }

        private void ThumbE_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                vm.Width = Math.Max(MinWindowWidth, vm.Width + e.Vector.X);
            }
        }

        private void ThumbW_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                if (vm.Width - e.Vector.X < MinWindowWidth) {
                    if (vm.X + (vm.Width - MinWindowWidth) < 0)
                        return;
                    vm.X = vm.X + (vm.Width - MinWindowWidth);
                }
                else
                {
                    if (vm.X + e.Vector.X < 0)
                        return;
                    vm.X = vm.X + e.Vector.X;
                }
                vm.Width = Math.Max(MinWindowWidth, vm.Width - e.Vector.X);
            }
        }

        private void ThumbN_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                if (vm.Height - e.Vector.Y < MinWindowHeight)
                {
                    if (vm.Y + (vm.Height - MinWindowHeight) < 0)
                        return;
                    vm.Y = vm.Y + (vm.Height - MinWindowHeight);
                }
                else
                {
                    if (vm.Y + e.Vector.Y < 0)
                        return;
                    vm.Y = vm.Y + e.Vector.Y;
                }
                vm.Height = Math.Max(MinWindowHeight, vm.Height - e.Vector.Y);
            }
        }

        private void ThumbMove_DragDelta(object sender, Avalonia.Input.VectorEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                if (vm.IsMaximized && vm.IsMinimized == false)
                    return;
                if (vm.IsMinimized)
                {
                    vm.MiniX = Math.Max(0, vm.MiniX + e.Vector.X);
                    vm.MiniY = Math.Max(0, vm.MiniY + e.Vector.Y);
                    return;
                }
                vm.X = Math.Max(0, vm.X + e.Vector.X);
                vm.Y = Math.Max(0, vm.Y + e.Vector.Y);
            }
        }

        private void Thumb_PreviewMouseLeftButtonDown(object sender, Avalonia.Input.TappedEventArgs e)
        {
            if (DataContext is MDIWindow vm &&
                vm.CanMaximize)
            {
                vm.Maximize();
            }
        }

        private void Grid_MouseButtonDown(object? sender, PointerPressedEventArgs e)
        {
            if (DataContext is MDIWindow vm)
            {
                vm.Activate();
            }
        }

    }
}

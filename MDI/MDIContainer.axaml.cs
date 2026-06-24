using SeaMapper2.ViewModels;
using Avalonia.Controls;
using System.Diagnostics;
using System;

namespace SeaMapper2.MDI
{
    /// <summary>
    /// Interaction logic for MDIContainer.xaml
    /// </summary>
    public partial class MDIContainer : UserControl
    {

        public MDIContainer()
        {
            InitializeComponent();
        }

        private void ScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel vm)
            {
                    vm.ViewportHeight = e.NewSize.Height;
                    vm.ViewportWidth = e.NewSize.Width;
            }
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel vm)
            {
                // vm.ViewportHeight = ((ScrollViewer)sender).Height;
                // vm.ViewportWidth = ((ScrollViewer)sender).Width;
            }
        }
    }
}
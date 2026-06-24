using SeaMapper2.ViewModels;
using Avalonia.Controls;
using System.Diagnostics;
using System;

namespace SeaMapper2.MDI
{
    /// <summary>
    /// Interaction logic for MDIContainer.xaml
    /// </summary>
    public partial class MDITabbed : UserControl
    {

        public MDITabbed()
        {
            InitializeComponent();
            
        }
        private void TabControl_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // e.AddedItems innehåller det/de objekt som just valdes
        if (e.AddedItems.Count > 0 && e.AddedItems[0] is MDIWindow w)
        {
            w.Activate();
        }
    }
    }
}
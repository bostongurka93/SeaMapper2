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
    public partial class MDIWindowTabbed : UserControl
    {
        const double MinWindowHeight = 53;
        const double MinWindowWidth = 250;


        public MDIWindowTabbed()
        {
            InitializeComponent();
        }

    }
}

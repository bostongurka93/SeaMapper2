using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using SeaMapper2.Document;

namespace SeaMapper2.MDI
{
    public class MDIWindow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public event WindowCloseEventHandler? RequestClose;
        public delegate void WindowCloseEventHandler(object sender);

        public event LayoutChangeEventHandler? LayoutChanged;
        public delegate void LayoutChangeEventHandler(object sender);

        public event ActivateWindowEventHandler? ActivateWindow;
        public delegate void ActivateWindowEventHandler(object sender);

        public event MinimizeWindowEventHandler? MinimizeWindow;
        public delegate void MinimizeWindowEventHandler(object sender);

        public MDIWindow()
        {
            _x = 25;
            _y = 25;
            _width = 300;
            _height = 175;
            _zIndex = 0;
            _isActive = true;
            _canMinimize = true;
            _canMaximize = true;
            _canClose = true;
        }

        public void Exit()
        {
            if (Document == null)
                return;
            if (Document.CanClose == false)
                return;
            RequestClose?.Invoke(this);
        }

        public void Minimize()
        {
            IsMinimized = !IsMinimized;
            if (!IsMinimized) {
                MiniX = 0; MiniY = 0;}
            LayoutChanged?.Invoke(this);
            MinimizeWindow?.Invoke(this);
        }

        public void Maximize()
        {
            IsMaximized = !IsMaximized;
            IsMinimized = false;
            LayoutChanged?.Invoke(this);
        }

        public void Activate()
        {
            ActivateWindow?.Invoke(this);
        }

        private Bitmap? _icon;
        public Bitmap? Icon
        {
            get { return _icon; }
            set
            {
                if (_icon != value)
                {
                    _icon = value;
                    OnPropertyChanged();
                }
            }
        }

        private string? _title;
        public string? Title
        {
            get { return _title; }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _x;
        public double X
        {
            get { return _x; }
            set
            {
                if (value != _x)
                {
                    _x = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }

        private double _y;
        public double Y
        {
            get { return _y; }
            set
            {
                if (value != _y)
                {
                    _y = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }

        private double _minix;
        public double MiniX
        {
            get { return _minix; }
            set
            {
                if (value != _minix)
                {
                    _minix = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }

        private double _miniy;
        public double MiniY
        {
            get { return _miniy; }
            set
            {
                if (value != _miniy)
                {
                    _miniy = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }

        private double _width;
        public double Width
        {
            get { return _width; }
            set
            {
                if (_width != value)
                {
                    _width = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }
        private double _height;
        public double Height
        {
            get { return _height; }
            set
            {
                if (_height != value)
                {
                    _height = value;
                    OnPropertyChanged();
                    LayoutChanged?.Invoke(this);
                }
            }
        }

        private int _zIndex;
        public int ZIndex
        {
            get { return _zIndex; }
            set
            {
                if (_zIndex != value)
                {
                    _zIndex = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isActive;
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isMinimized;
        public bool IsMinimized
        {
            get { return _isMinimized; }
            set
            {
                if (value != _isMinimized)
                {
                    _isMinimized = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _isMaximized;
        public bool IsMaximized
        {

            get { return _isMaximized; }
            set
            {
                if (value != _isMaximized)
                {
                    _isMaximized = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _canClose;
        public bool CanClose
        {

            get { return _canClose; }
            set
            {
                if (value != _canClose)
                {
                    _canClose = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _canMaximize;
        public bool CanMaximize
        {

            get { return _canMaximize; }
            set
            {
                if (value != _canMaximize)
                {
                    _canMaximize = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _canMinimize;
        public bool CanMinimize
        {

            get { return _canMinimize; }
            set
            {
                if (value != _canMinimize)
                {
                    _canMinimize = value;
                    OnPropertyChanged();
                }
            }
        }

        private ChartDocument? _document;
        public ChartDocument? Document
        {
            get { return _document; }
            set
            {
                if (_document != value)
                {
                    _document = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

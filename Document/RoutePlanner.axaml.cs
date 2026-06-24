using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Mail;
using System.Net.WebSockets;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SeaMapper2.MDI;
using SeaMapper2.Model;
using SeaMapper2.res;
using SeaMapper2.res.Services;
using SeaMapper2.ViewModels;
using Tmds.DBus.Protocol;

namespace SeaMapper2.Document
{
    partial class RoutePlanner : Window
    {
        public RoutePlanner()
        {
            AvaloniaXamlLoader.Load(this);
            WindowDecorations = WindowDecorations.Full;
        }

        public static void Show(Window parent, MainWindowViewModel vm)
        {
            var routePlanner = new RoutePlanner()
            {
                Title = Lang.Resources.RoutePlanner,
                RequestedThemeVariant = parent.RequestedThemeVariant,
                DataContext = vm
            };

            ChartDocument? doc = null;
            foreach (MDIWindow w in vm.Windows)
            {
                if (w.IsActive && w.Document != null)
                {
                    doc = w.Document;
                }
            }
            if (doc == null)
                return;

            var path = routePlanner.FindControl<TextBlock>("PathText");
            var name = routePlanner.FindControl<TextBox>("NameText");
            var loadRoute = routePlanner.FindControl<Button>("LoadRoute");
            var startRoute = routePlanner.FindControl<Button>("StartRoute");
            var distanceText = routePlanner.FindControl<TextBlock>("DistanceText");
            var undo = routePlanner.FindControl<Button>("Undo");
            var redo = routePlanner.FindControl<Button>("Redo");
            var toList = routePlanner.FindControl<Button>("ToList");
            var save = routePlanner.FindControl<Button>("Save");
            var close = routePlanner.FindControl<Button>("CloseButton");
            if (path == null || name == null || loadRoute == null || startRoute == null || close == null || undo == null || redo == null || distanceText == null || toList == null || save == null)
            {
                return;
            }
            if (doc.RouteFile.Name != null)
                name.Text = doc.RouteFile.Name;
            if (doc.RouteFile.Path != null)
                path.Text = doc.RouteFile.Path;

            name.TextChanged += (s, e) =>
            {
                if (name.Text == null)
                    return;
                doc.RouteFile.Name = name.Text;
            };
            doc.RouteFile.Waypoints.CollectionChanged += (s, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (INotifyPropertyChanged item in e.NewItems)
                    {
                        item.PropertyChanged += (sender, args) => SetDistance();
                    }
                }

                SetDistance();
            };

            foreach (var wp in doc.RouteFile.Waypoints)
            {
                wp.PropertyChanged += (s, e) => SetDistance();
            }

            void SetDistance()
            {
                distanceText.Text = doc.RouteFile.GetDistance((double)doc.Chart.GetHeight() / doc.Chart.Points[1].Y).ToString("0");
            }

            loadRoute.Click += (sender, e) => { _ = LoadFileAsync(); };

            startRoute.Click += (sender, e) =>
            {
                doc.Route = !doc.Route;
                if (doc.Route)
                    startRoute.Content = Lang.Resources.StopRoute;
                else
                    startRoute.Content = Lang.Resources.StartRoute;
            };

            distanceText.Text = doc.RouteFile.GetDistance((double)doc.Chart.GetHeight() / doc.Chart.Points[1].X).ToString("0");
            undo.Click += (sender, e) => doc.RouteFile.Undo();
            redo.Click += (sender, e) => doc.RouteFile.Redo();
            toList.Click += (sender, e) =>
            {
                string s = doc.RouteFile.ToList((double)doc.Chart.GetHeight() / doc.Chart.Points[1].X, doc.Chart.UL);
                res.PreviewText.Show(routePlanner, s);
            };
            save.Click += (sender, e) => _ = SaveFileAsync();
            close.Click += (sender, e) =>
            {
                routePlanner.Close();
            };

            async Task LoadFileAsync()
            {
                if (!doc.RouteFile.Saved)
                {
                    MessageBox.MessageBoxResult res = await MessageBox.Show(routePlanner, Lang.Resources.SaveCurrentRoute, Lang.Resources.UnsavedChanges, MessageBox.MessageBoxButtons.YesNo);
                    if (res == MessageBox.MessageBoxResult.Yes)
                        await SaveFileAsync();
                }
                vm.ErrorMessages?.Clear();
                try
                {
                    var filesService = App.Current?.Services?.GetService<IFilesService>();
                    if (filesService is null) throw new NullReferenceException("Missing File Service.");

                    var file = await filesService.OpenFileAsync(Lang.Resources.OpenRouteFile, ["*.smr"], Lang.Resources.SeaMapperRoute, false);
                    if (file is null) return;

                    try
                    {
                        doc.RouteFile.LoadRoute(file.Path.LocalPath);

                        doc.RouteFile.Waypoints.CollectionChanged += (s, e) =>
                        {
                            if (e.NewItems != null)
                            {
                                foreach (INotifyPropertyChanged item in e.NewItems)
                                {
                                    item.PropertyChanged += (sender, args) => SetDistance();
                                }
                            }

                            SetDistance();
                        };
                        foreach (var wp in doc.RouteFile.Waypoints)
                        {
                            wp.PropertyChanged += (s, e) => SetDistance();
                        }
                        SetDistance();

                        Debug.WriteLine(doc.RouteFile.Name);
                        Debug.WriteLine(doc.RouteFile.Path);

                        if (doc.RouteFile.Name != null)
                            name.Text = doc.RouteFile.Name;
                        if (doc.RouteFile.Path != null)
                            path.Text = doc.RouteFile.Path;

                    }
                    catch (Exception e)
                    {
                        vm.ErrorMessages?.Add(e.Message);
                        return;
                    }
                }
                catch (Exception e)
                {
                    vm.ErrorMessages?.Add(e.Message);
                    return;
                }
            }

            async Task SaveFileAsync()
            {
                vm.ErrorMessages?.Clear();
                try
                {
                    var filesService = App.Current?.Services?.GetService<IFilesService>();
                    if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

                    var file = await filesService.SaveFileAsync(Lang.Resources.SaveRouteTitle, Lang.Resources.SeaMapperRoute, ["*.smr"], Lang.Resources.Route);
                    if (file is null) return;

                    try
                    {
                        doc.RouteFile.SaveRoute(file.Path.LocalPath);
                    }
                    catch (Exception e)
                    {
                        vm.ErrorMessages?.Add(e.Message);
                        return;
                    }
                }
                catch (Exception e)
                {
                    vm.ErrorMessages?.Add(e.Message);
                    return;
                }
            }

            routePlanner.Closing += async (sender, e) =>
            {
                if (doc.RouteFile.Saved)
                {
                    doc.Route = false;
                    e.Cancel = false;
                    return;
                }

                e.Cancel = true;

                if (!doc.RouteFile.Saved)
                {
                    var res = await MessageBox.Show(routePlanner, Lang.Resources.SaveRouteText, Lang.Resources.SaveRoute, MessageBox.MessageBoxButtons.YesNo);
                    if (res == MessageBox.MessageBoxResult.Yes)
                    {
                        await SaveFileAsync();
                        doc.RouteFile.Saved = true;
                        routePlanner.Close();
                    }
                    else
                    {
                        doc.RouteFile.Saved = true;
                        routePlanner.Close();
                    }
                }

            };
            if (parent != null)
                routePlanner.Show(parent);
            else routePlanner.Show();
        }
    }
}

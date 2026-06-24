using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SeaMapper2.res.Services;

namespace SeaMapper2.res;

public partial class PreviewText : Window
{
    public PreviewText()
    {
        AvaloniaXamlLoader.Load(this);
        WindowDecorations = WindowDecorations.Full;
    }

    public static void Show(Window parent, string s)
    {
        var textPreview = new PreviewText()
        {
            Title = Lang.Resources.TextPreview,
            RequestedThemeVariant = parent.RequestedThemeVariant
        };

        var closeBtn = textPreview.FindControl<Button>("CloseButton");
        var saveBtn = textPreview.FindControl<Button>("SaveButton");
        var textBox = textPreview.FindControl<TextBox>("textBox");

        if (closeBtn == null || saveBtn == null || textBox == null)
        {
            return;
        }

        textBox.Text = s;

        closeBtn.Click += (s, e) =>
        {
            textPreview.Close();
        };

        saveBtn.Click += (s, e) => { _ = SaveFileAsync(); };

        async Task SaveFileAsync()
        {
            try
            {
                var filesService = App.Current?.Services?.GetService<IFilesService>();
                if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

                var file = await filesService.SaveFileAsync(Lang.Resources.SaveRouteTitle, Lang.Resources.TextFile, ["*.txt"], Lang.Resources.Route);
                if (file is null) return;

                try
                {
                    using (StreamWriter txtFile = new StreamWriter(file.Path.LocalPath))
                    {
                        txtFile.Write(textBox.Text);
                    }
                }
                catch (Exception)
                {
                    return;
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        if (parent != null)
            textPreview.Show(parent);
        else textPreview.Show();
    }
}
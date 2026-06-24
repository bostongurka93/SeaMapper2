using System;
using System.Drawing;
using Avalonia.Media.Imaging;
using System.IO;
using System.IO.Compression;
using System.Xml;
using System.Data.Common;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;


namespace SeaMapper2.Model
{
    public class ChartProject
    {
        public ChartProject(List<Chart> charts, string? path)
        {
            Charts = charts;
            Path = path;
        }

        public List<Chart> Charts;
        public string? Path;

        public void SaveProject(string path)
        {
            XmlDocument chartProjectXml = new XmlDocument();
            XmlElement charts = chartProjectXml.CreateElement("Charts");

            int sourceName = 0;
            foreach (Chart chart in Charts)
            {
                XmlElement c = chartProjectXml.CreateElement("Chart");

                // Skriv ner bild sökvägarna
                XmlElement sources = chartProjectXml.CreateElement("Sources");
                if (chart.ChartsSources != null)
                {

                    foreach (string s in chart.ChartsSources)
                    {
                        XmlElement source = chartProjectXml.CreateElement("Source");
                        source.InnerText = sourceName.ToString() + ".smi";
                        sources.AppendChild(source);
                        sourceName++;
                    }
                }
                c.AppendChild(sources);

                // Skriv ner projektnamnet
                if (chart.Name != null)
                {
                    XmlElement chartName = chartProjectXml.CreateElement("Name");
                    chartName.InnerText = chart.Name;
                }

                // Skriv ner koordinater & punkter
                XmlElement coords = chartProjectXml.CreateElement("Coordinates");
                for (int i = 0; i < chart.Coordinates.Length; i++)
                {
                    XmlElement c1 = chartProjectXml.CreateElement("Coordinate");
                    XmlElement c2 = chartProjectXml.CreateElement("Coordinate");
                    XmlElement p = chartProjectXml.CreateElement("Point");

                    c2.InnerText = chart.Coordinates[i].E.ToString() + ";" + chart.Coordinates[i].N.ToString();
                    p.InnerText = chart.Points[i].X.ToString() + ";" + chart.Points[i].Y.ToString();

                    c1.AppendChild(c2);
                    c1.AppendChild(p);

                    coords.AppendChild(c1);
                }
                c.AppendChild(coords);

                charts.AppendChild(c);
            }
            chartProjectXml.AppendChild(charts);


            string fileName = System.IO.Path.GetTempPath() + Guid.NewGuid().ToString() + ".smd";

            sourceName = 0;
            using (FileStream zipToOpen = new FileStream(fileName, FileMode.Create))
            {
                using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
                {
                    ZipArchiveEntry SeaMapper2Entry = archive.CreateEntry("SeaMapper2.xml");
                    using (StreamWriter writer = new StreamWriter(SeaMapper2Entry.Open()))
                    {
                        writer.Write(chartProjectXml.OuterXml);
                    }

                    // Lägg in alla bilder i projektfilen
                    foreach (Chart chart in Charts)
                    {

                        if (chart.ChartsSources != null)
                        {
                            foreach (string s in chart.ChartsSources)
                            {
                                if (File.Exists(s))
                                {
                                    ZipArchiveEntry picture = archive.CreateEntry(sourceName.ToString() + ".smi");
                                    using (var pictureStream = picture.Open())
                                    {
                                        using (Stream stream = File.Open(s, FileMode.Open))
                                        {
                                            stream.CopyTo(pictureStream);
                                        }
                                    }
                                    sourceName++;
                                }
                                else
                                {
                                    if (Path != null)
                                    {
                                        using (ZipArchive beforeArchive = ZipFile.Open(Path, ZipArchiveMode.Read))
                                        {
                                            ZipArchiveEntry? bitmap = beforeArchive.GetEntry(s);
                                            if (bitmap != null)
                                            {
                                                ZipArchiveEntry picture = archive.CreateEntry(sourceName.ToString() + ".smi");
                                                using (var pictureStream = picture.Open())
                                                {
                                                    using (Stream stream = bitmap.Open())
                                                    {
                                                        stream.CopyTo(pictureStream);
                                                    }
                                                    sourceName++;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            // Äntligen f***ing hell vad det tog tid, att ja inte bara gjorde detta från början, de behöver inte gå skitsnabbt
            File.Move(fileName, path, true);

            //Tror detta borde fungera nu, förhoppningsvis
            // Nu kommer det roliga å testa å fixa så att de går å skapa nya project :)
        }

        public static ChartProject OpenProject(string path)
        {
            Debug.WriteLine(path);
            if (!File.Exists(path))
                throw new FileNotFoundException("File was not found");
            List<Chart>? Charts = null;
            using (ZipArchive archive = ZipFile.Open(path, ZipArchiveMode.Read))
            {

                ZipArchiveEntry entry = archive.GetEntry("SeaMapper2.xml")
                    ?? throw new FileNotFoundException("Not a SeaMapper2 file or the file is corrupted");


                XmlDocument chartProjectXml = new XmlDocument();
                chartProjectXml.Load(entry.Open());
                XmlNodeList? chartsNode = chartProjectXml.SelectNodes("Charts/Chart");

                if (chartsNode == null)
                    throw new NullReferenceException("No chart was found or the file is corrupted");
                int chartCount = 0;
                foreach (XmlNode chartNode in chartsNode)
                {
                    // Gå igenom alla sources och lägg till dem i rätt fält
                    XmlNodeList? sourcesNode = chartNode.SelectNodes("Sources/Source")
                        ?? throw new NullReferenceException("No chart source was found for chart");
                    string[] sources = new string[sourcesNode.Count];
                    int sourceCount = 0;
                    foreach (XmlNode sourceNode in sourcesNode)
                    {
                        string source = sourceNode.InnerText
                        ?? throw new NullReferenceException("No chart source was found for chart");

                        sources[sourceCount] = source;
                        sourceCount++;
                        Debug.WriteLine(source);
                    }

                    // Gå igenom alla namn och lägg till dem i rätt fält
                    string? name = null;
                    var nameNode = chartNode["Name"];
                    if (nameNode != null && nameNode.InnerText != null)
                    {
                        name = nameNode.InnerText;
                    }

                    // Gå igenom alla Coordinates och lägg dem i fälten
                    XmlNodeList? coordinatesNode = chartNode.SelectNodes("Coordinates/Coordinate")
                        ?? throw new NullReferenceException("No coordinates was found for chart");
                    Avalonia.Point[] points = new Avalonia.Point[coordinatesNode.Count];
                    Coordinate[] coordinates = new Coordinate[coordinatesNode.Count];
                    int coordinateCount = 0;
                    foreach (XmlNode coordinateNode in coordinatesNode)
                    {
                        string coordinate = coordinateNode["Coordinate"]?.InnerText
                        ?? throw new NullReferenceException("No coordinate was found for chart");
                        try
                        {
                            // Testa ladda koordinaten från filen
                            coordinates[coordinateCount] = new Coordinate(decimal.Parse(coordinate.Split(';')[0], CultureInfo.InvariantCulture), decimal.Parse(coordinate.Split(';')[1], CultureInfo.InvariantCulture));
                            //string output = value.ToString(CultureInfo.InvariantCulture);
                        }
                        catch
                        {
                            throw new FormatException("Problem parsing coordinate");
                        }

                        string point = coordinateNode["Point"]?.InnerText
                            ?? throw new NullReferenceException("No coordinate point was found for chart");
                        try
                        {
                            // Testa ladda punkten från filen
                            points[coordinateCount] = new Avalonia.Point(double.Parse(point.Split(';')[0]), double.Parse(point.Split(';')[1]));
                        }
                        catch
                        {
                            throw new FormatException("Problem parsing coordinate point");
                        }
                        coordinateCount++;
                        Debug.WriteLine($"{coordinate} : {point}");
                    }
                    if (coordinates.Length != points.Length)
                        throw new Exception("Coordinates are not equal");

                    Bitmap image;
                    // Ladda standard bilden(anta att sources[0]) annars ladda defualt:
                    if (sources != null && sources.Length >= 1)
                    {
                        ZipArchiveEntry? bitmap = archive.GetEntry(sources[0]);
                        Debug.WriteLine(bitmap);
                        if (bitmap != null)
                        {
                            // Streamen ska vara seekable?
                            using (Stream entryStream = bitmap.Open())
                            {
                                using MemoryStream ms = new MemoryStream();
                                entryStream.CopyTo(ms);
                                ms.Position = 0;
                                image = new Bitmap(ms);
                            }
                        }
                        else
                        {
                            using (Stream? s = typeof(Chart).Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperDefault.png"))
                            {
                                if (s != null)
                                {
                                    image = new Bitmap(s);
                                }
                                else
                                    throw new NotSupportedException("Application not compiled with requiered resource: SeaMapperDefault.png");
                            }
                        }
                    }
                    else
                    {
                        using (Stream? s = typeof(Chart).Assembly.GetManifestResourceStream("SeaMapper2.res.SeaMapperDefault.png"))
                        {
                            if (s != null)
                            {
                                image = new Bitmap(s);
                            }
                            else
                                throw new NotSupportedException("Application not compiled with requiered resource: SeaMapperDefault.png");
                        }
                    }


                    // tillslut gör kortet(anta coordinates[0] & [1]): 

                    try
                    {
                        if (Charts == null)
                            Charts = new List<Chart> { new Chart(coordinates[0], coordinates[1], image, points, coordinates, sources, name) };
                        else
                            Charts.Add(new Chart(coordinates[0], coordinates[1], image, points, coordinates, sources, name));
                    }
                    catch
                    {
                        throw new FormatException("File must conatin at least two coordinates");
                    }

                    chartCount++;
                }
                if (Charts == null)
                    throw new NullReferenceException("No charts in file");
                return new ChartProject(Charts, path);
            }
        }
    }
    public class Chart
    {
        public Chart(Coordinate upperLeft, Coordinate lowerRight, Bitmap source, Avalonia.Point[] points, Coordinate[] coordinates, string[]? chartsSources = null, string? name = null)
        {
            UL = upperLeft;
            LR = lowerRight;
            _chart = source;
            ChartsSources = chartsSources;
            Points = points;
            Coordinates = coordinates;
            Name = name;
        }

        public Coordinate UL;
        public Coordinate LR;

        public Avalonia.Point[] Points;
        public Coordinate[] Coordinates;
        public string[]? ChartsSources;
        public string? Name;

        private Bitmap _chart;
        public Bitmap ActiveChart
        {
            get => _chart;
            set { _chart = value; }
        }

        public decimal GetHeight()
        {
            return (UL.N - LR.N) * 60;
        }

        public decimal GetWidth()
        {
            decimal height = UL.N - LR.N;
            decimal delta = height / (decimal)Points[1].Y;
            return (decimal)Points[1].X * delta * 60;
        }

        public bool ChangeSource(string path)
        {
            ChartsSources = [path];

            using (Stream entryStream = File.Open(path, FileMode.Open))
            {
                using MemoryStream ms = new MemoryStream();
                entryStream.CopyTo(ms);
                ms.Position = 0;
                // lwk inte rätt sätt
                try
                {
                    ActiveChart = new Bitmap(ms);
                }
                catch
                {
                    return false;
                }
                Points[1] = new Avalonia.Point(ActiveChart.PixelSize.Width, ActiveChart.PixelSize.Height);
                return true;
            }
        }
    }

    public struct Coordinate
    {
        public Coordinate(decimal n, decimal e)
        {
            N = n;
            E = e;
        }

        public decimal N;
        public decimal E;

        public override string ToString()
        {
            // 00° 00,000'N 00° 00,000'E
            return $"{Math.Floor(N):000}° {Math.Round((N - Math.Floor(N)) * 60, 3):00.000}'N {Math.Floor(E):000}° {Math.Round((E - Math.Floor(E)) * 60, 3):00.000}'E";
        }

        static public Coordinate Parse(string s)
        {
            var parts = s.Replace(',', '.').Split(new[] { '°', '\'', 'N', 'E', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // parts[0]=N-deg, parts[1]=N-min, parts[2]=E-deg, parts[3]=E-min
            decimal n = decimal.Parse(parts[0], CultureInfo.InvariantCulture) + (decimal.Parse(parts[1], CultureInfo.InvariantCulture) / 60m);
            decimal e = decimal.Parse(parts[2], CultureInfo.InvariantCulture) + (decimal.Parse(parts[3], CultureInfo.InvariantCulture) / 60m);

            return new Coordinate(n, e);

        }

        public readonly decimal[] GetGR()
        {
            return [Math.Floor(N), Math.Floor(E)];
        }

        public readonly decimal[] GetMN()
        {
            return [Math.Floor((N - Math.Floor(N)) * 60), Math.Floor((E - Math.Floor(E)) * 60)];
        }

        public readonly decimal[] GetSE()
        {
            return [Math.Round((((N - Math.Floor(N)) * 60) - Math.Floor((N - Math.Floor(N)) * 60)) * 1000, 0), Math.Round((((E - Math.Floor(E)) * 60) - Math.Floor((E - Math.Floor(E)) * 60)) * 1000, 0)];
        }

        public readonly string[] GetStringArr()
        {
            string[] s =
            [
                GetGR()[0].ToString("00"),
                GetMN()[0].ToString("00"),
                GetSE()[0].ToString("000"),
                GetGR()[1].ToString("00"),
                GetMN()[1].ToString("00"),
                GetSE()[1].ToString("000"),
            ];
            return s;
        }

    }
}

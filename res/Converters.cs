

using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SeaMapper2.res.Converters
{
    public class PixelScalingConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is int physicalSize && values[1] is double scaling)
        {
            // Dividera fysiska pixlar med skalningsfaktorn (t.ex. 1.5 för 150%)
            return physicalSize / scaling;
        }
        return Double.NaN;
    }
}
}
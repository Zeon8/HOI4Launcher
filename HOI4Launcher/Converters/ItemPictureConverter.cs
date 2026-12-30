using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace HOI4Launcher.Converters;

public class ItemPictureConverter : IValueConverter
{
    private Bitmap? _bitmap;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string path)
            return new Bitmap(path);

        _bitmap ??= new Bitmap(AssetLoader.Open(new Uri("avares://HOI4Launcher/Assets/noimage.png")));
        return _bitmap;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

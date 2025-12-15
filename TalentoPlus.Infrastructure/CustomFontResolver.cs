using PdfSharp.Fonts;
using System.IO;
using System.Reflection;

namespace TalentoPlus.Infrastructure;

public class CustomFontResolver : IFontResolver
{
    public string DefaultFontName => "Arial";

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (familyName.Equals("Arial", StringComparison.CurrentCultureIgnoreCase) || familyName.Equals("Verdana", StringComparison.CurrentCultureIgnoreCase))
        {
            if (isBold && isItalic) return new FontResolverInfo("Arial#bi");
            if (isBold) return new FontResolverInfo("Arial#b");
            if (isItalic) return new FontResolverInfo("Arial#i");
            return new FontResolverInfo("Arial#");
        }
        return new FontResolverInfo("Arial#");
    }

    public byte[] GetFont(string faceName)
    {
        string fontFile;
        switch (faceName)
        {
            case "Arial#": fontFile = "LiberationSans-Regular.ttf"; break;
            case "Arial#b": fontFile = "LiberationSans-Bold.ttf"; break;
            case "Arial#i": fontFile = "LiberationSans-Italic.ttf"; break;
            case "Arial#bi": fontFile = "LiberationSans-BoldItalic.ttf"; break;
            default: fontFile = "LiberationSans-Regular.ttf"; break;
        }

        // Linux path for fonts-liberation
        var fontPath = $"/usr/share/fonts/truetype/liberation/{fontFile}";
        
        if (File.Exists(fontPath))
        {
            return File.ReadAllBytes(fontPath);
        }
        
        // Fallback or error
        throw new FileNotFoundException($"Font file not found: {fontPath}");
    }
}

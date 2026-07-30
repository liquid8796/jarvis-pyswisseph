using System.Globalization;

namespace VedicAstro.Core.Domain;

/// <summary>Angle helpers shared by every calculator. All longitudes are degrees in [0, 360).</summary>
public static class AngleUtil
{
    public const double NakshatraSpan = 360.0 / 27.0;   // 13°20'
    public const double PadaSpan = 360.0 / 108.0;       // 3°20'

    public static double Normalize360(double degrees)
    {
        var d = degrees % 360.0;
        return d < 0 ? d + 360.0 : d;
    }

    /// <summary>Circular distance between two longitudes, result in [0, 180].</summary>
    public static double Separation(double a, double b)
    {
        var d = Math.Abs(Normalize360(a) - Normalize360(b));
        return d > 180.0 ? 360.0 - d : d;
    }

    public static ZodiacSign SignOf(double longitude) =>
        (ZodiacSign)(int)(Normalize360(longitude) / 30.0);

    public static double DegreeInSign(double longitude) => Normalize360(longitude) % 30.0;

    /// <summary>0-based nakshatra index (0 = Ashwini … 26 = Revati).</summary>
    public static int NakshatraIndexOf(double longitude) =>
        Math.Min(26, (int)(Normalize360(longitude) / NakshatraSpan));

    /// <summary>Pada (quarter) of the nakshatra, 1..4.</summary>
    public static int PadaOf(double longitude) =>
        (int)(Normalize360(longitude) / PadaSpan) % 4 + 1;

    /// <summary>Fraction [0,1) already traversed inside the current nakshatra.</summary>
    public static double NakshatraFraction(double longitude)
    {
        var pos = Normalize360(longitude) / NakshatraSpan;
        return pos - Math.Floor(pos);
    }

    /// <summary>Formats degrees as 23°45′12″.</summary>
    public static string ToDms(double degrees)
    {
        degrees = Math.Abs(degrees);
        var d = (int)degrees;
        var mTotal = (degrees - d) * 60.0;
        var m = (int)mTotal;
        var s = (int)Math.Round((mTotal - m) * 60.0);
        if (s == 60) { s = 0; m++; }
        if (m == 60) { m = 0; d++; }
        return string.Create(CultureInfo.InvariantCulture, $"{d}°{m:00}′{s:00}″");
    }

    /// <summary>Formats a longitude as degree-in-sign, e.g. "15°30′10″".</summary>
    public static string ToSignDms(double longitude) => ToDms(DegreeInSign(longitude));
}

namespace VedicAstro.Core.Domain;

/// <summary>The five limbs (panchanga) of the birth moment plus sunrise/sunset context.</summary>
public sealed class Panchanga
{
    /// <summary>Tithi number 1..30 across both pakshas (15 = Purnima, 30 = Amavasya).</summary>
    public required int TithiNumber { get; init; }
    public required string TithiName { get; init; }
    public required string Paksha { get; init; }

    /// <summary>Weekday at sunrise, 0 = Sunday.</summary>
    public required int VaraIndex { get; init; }
    public required string VaraName { get; init; }

    public required int NakshatraIndex { get; init; }
    public required string NakshatraName { get; init; }
    public required int NakshatraPada { get; init; }
    public required Planet NakshatraLord { get; init; }

    public required int YogaIndex { get; init; }
    public required string YogaName { get; init; }

    public required int KaranaIndex { get; init; }
    public required string KaranaName { get; init; }

    /// <summary>Sunrise/sunset in the birth place's local time; null when not computable (polar edge cases).</summary>
    public DateTime? SunriseLocal { get; init; }
    public DateTime? SunsetLocal { get; init; }
}

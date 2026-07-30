namespace VedicAstro.Core.Domain;

/// <summary>
/// The five limbs (panchanga) of the birth moment plus sunrise/sunset context.
/// Stores only language-neutral indices; display names are resolved via
/// <c>Reference.Localize</c> so results can be re-rendered in any language.
/// </summary>
public sealed class Panchanga
{
    /// <summary>Tithi number 1..30 across both pakshas (15 = Purnima, 30 = Amavasya).</summary>
    public required int TithiNumber { get; init; }

    public bool IsShuklaPaksha => TithiNumber <= 15;

    /// <summary>Weekday at sunrise, 0 = Sunday.</summary>
    public required int VaraIndex { get; init; }

    public required int NakshatraIndex { get; init; }
    public required int NakshatraPada { get; init; }
    public required Planet NakshatraLord { get; init; }

    /// <summary>0-based index into the 27 nitya yogas.</summary>
    public required int YogaIndex { get; init; }

    /// <summary>0-based half-tithi index 0..59.</summary>
    public required int KaranaIndex { get; init; }

    /// <summary>Sunrise/sunset in the birth place's local time; null when not computable (polar edge cases).</summary>
    public DateTime? SunriseLocal { get; init; }
    public DateTime? SunsetLocal { get; init; }
}

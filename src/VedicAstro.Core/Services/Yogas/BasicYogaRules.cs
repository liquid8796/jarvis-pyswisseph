using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Services.Yogas;

/// <summary>Gajakesari: Jupiter in a kendra (1/4/7/10) from the Moon.</summary>
public sealed class GajakesariYogaRule : IYogaRule
{
    private static readonly int[] Kendras = [1, 4, 7, 10];

    public IEnumerable<YogaResult> Evaluate(YogaContext ctx)
    {
        if (Kendras.Contains(ctx.HouseFrom(Planet.Moon, Planet.Jupiter)))
            yield return new YogaResult("Gajakesari Yoga",
                "Sao Mộc ở kendra (nhà 1/4/7/10) tính từ Mặt Trăng — trí tuệ, danh tiếng, phẩm giá.",
                "Jupiter in a kendra (house 1/4/7/10) from the Moon — wisdom, fame, dignity.");
    }
}

/// <summary>Budhaditya: Sun and Mercury conjunct in one sign.</summary>
public sealed class BudhadityaYogaRule : IYogaRule
{
    public IEnumerable<YogaResult> Evaluate(YogaContext ctx)
    {
        if (ctx.Planets[Planet.Sun].Sign == ctx.Planets[Planet.Mercury].Sign)
            yield return new YogaResult("Budhaditya Yoga",
                "Mặt Trời và Sao Thủy đồng cung — thông minh, khéo léo trong giao tiếp và học thuật.",
                "Sun and Mercury conjunct — intelligence, skill in communication and scholarship.");
    }
}

/// <summary>Chandra-Mangala: Moon and Mars conjunct in one sign.</summary>
public sealed class ChandraMangalaYogaRule : IYogaRule
{
    public IEnumerable<YogaResult> Evaluate(YogaContext ctx)
    {
        if (ctx.Planets[Planet.Moon].Sign == ctx.Planets[Planet.Mars].Sign)
            yield return new YogaResult("Chandra-Mangala Yoga",
                "Mặt Trăng và Sao Hỏa đồng cung — năng lực kiếm tiền, tinh thần dám nghĩ dám làm.",
                "Moon and Mars conjunct — earning power and an enterprising spirit.");
    }
}

/// <summary>Pancha Mahapurusha: Ma/Me/Ju/Ve/Sa in own or exalted sign, in a kendra from lagna.</summary>
public sealed class PanchaMahapurushaYogaRule : IYogaRule
{
    private static readonly (Planet Planet, string Name, string Vi, string En)[] Definitions =
        [(Planet.Mars, "Ruchaka", "năng lượng, dũng khí, thủ lĩnh", "energy, courage, leadership"),
         (Planet.Mercury, "Bhadra", "trí tuệ, hùng biện, kinh doanh", "intellect, eloquence, business acumen"),
         (Planet.Jupiter, "Hamsa", "đạo đức, học vấn, được kính trọng", "virtue, learning, widely respected"),
         (Planet.Venus, "Malavya", "nghệ thuật, sung túc, hôn nhân tốt", "artistry, comfort, a good marriage"),
         (Planet.Saturn, "Sasa", "kỷ luật, quyền lực, bền bỉ", "discipline, authority, endurance")];

    private static readonly int[] Kendras = [1, 4, 7, 10];

    public IEnumerable<YogaResult> Evaluate(YogaContext ctx)
    {
        foreach (var (planet, name, vi, en) in Definitions)
        {
            var pos = ctx.Planets[planet];
            var strongSign = pos.Dignity is Dignity.Exalted or Dignity.Moolatrikona or Dignity.OwnSign;
            if (strongSign && Kendras.Contains(pos.House))
                yield return new YogaResult($"{name} Yoga (Pancha Mahapurusha)",
                    $"{Localize.Planet(planet, AppLanguage.Vi)} tại cung mạnh trong kendra — {vi}.",
                    $"{Localize.Planet(planet, AppLanguage.En)} strong in sign and placed in a kendra — {en}.");
        }
    }
}

/// <summary>Kemadruma (simplified): no graha besides the Sun in the 12th, 1st or 2nd from the Moon.</summary>
public sealed class KemadrumaYogaRule : IYogaRule
{
    public IEnumerable<YogaResult> Evaluate(YogaContext ctx)
    {
        var neighbours = ctx.Planets.Values
            .Where(p => p.Planet is not (Planet.Moon or Planet.Sun or Planet.Rahu or Planet.Ketu))
            .Select(p => ctx.HouseFrom(Planet.Moon, p.Planet))
            .Any(h => h is 12 or 1 or 2);

        if (!neighbours)
            yield return new YogaResult("Kemadruma Yoga",
                "Không có hành tinh (trừ Mặt Trời/nút) kề Mặt Trăng — cảm giác đơn độc; lưu ý các điều kiện hủy yoga.",
                "No planet (besides the Sun/nodes) adjacent to the Moon — loneliness tendency; check cancellation conditions.");
    }
}

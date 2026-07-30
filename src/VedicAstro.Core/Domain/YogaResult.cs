namespace VedicAstro.Core.Domain;

/// <summary>A planetary combination detected in the chart, with bilingual description.</summary>
public sealed record YogaResult(string Name, string DescriptionVi, string DescriptionEn)
{
    public string Description(AppLanguage lang) =>
        lang == AppLanguage.Vi ? DescriptionVi : DescriptionEn;
}

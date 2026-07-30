using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Abstractions;

/// <summary>Export options shared by all exporters.</summary>
public sealed record ExportOptions
{
    /// <summary>Append a ready-to-use interpretation prompt for an AI model.</summary>
    public bool IncludeInterpretationPrompt { get; init; } = true;

    /// <summary>Reference instant used to mark the "current" dasha, defaults to now.</summary>
    public DateTime? CurrentInstant { get; init; }

    /// <summary>Language of every rendered string (headings, names, prompt).</summary>
    public Domain.AppLanguage Language { get; init; } = Domain.AppLanguage.Vi;
}

/// <summary>Strategy for rendering a chart document into a file format.</summary>
public interface IChartExporter
{
    string FormatName { get; }
    string FileExtension { get; }
    string Export(ChartDocument document, ExportOptions? options = null);
}

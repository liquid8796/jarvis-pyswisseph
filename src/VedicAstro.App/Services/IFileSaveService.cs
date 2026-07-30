using System.IO;

namespace VedicAstro.App.Services;

/// <summary>UI-facing file dialog boundary so the view model stays testable.</summary>
public interface IFileSaveService
{
    /// <summary>Shows a save dialog and writes <paramref name="content"/>; returns the path or null if cancelled.</summary>
    string? SaveText(string suggestedFileName, string filter, string content);
}

public sealed class FileSaveService : IFileSaveService
{
    public string? SaveText(string suggestedFileName, string filter, string content)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            FileName = suggestedFileName,
            Filter = filter,
            AddExtension = true,
        };
        if (dialog.ShowDialog() != true)
            return null;

        File.WriteAllText(dialog.FileName, content, System.Text.Encoding.UTF8);
        return dialog.FileName;
    }
}

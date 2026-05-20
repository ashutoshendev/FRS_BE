using System.Text;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Frs;

namespace Q3.FRS.INTEGRATIONSERVICES.DocumentEngine;

public class DocumentEngineService : IDocumentEngineService
{
    public string BuildDocumentBody(string title, string versionNumber, IReadOnlyList<GeneratedSectionDto> sections)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"# {title}");
        builder.AppendLine($"Version: {versionNumber}");
        builder.AppendLine($"Generated On (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        builder.AppendLine();

        foreach (var section in sections.OrderBy(section => section.SortOrder))
        {
            builder.AppendLine($"## {section.Title}");
            builder.AppendLine(section.Content);
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }
}

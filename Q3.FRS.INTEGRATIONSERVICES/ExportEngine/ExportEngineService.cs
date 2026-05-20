using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Frs;
using Q3.FRS.UTILITY.Constants;

namespace Q3.FRS.INTEGRATIONSERVICES.ExportEngine;

public partial class ExportEngineService : IExportEngineService
{
    private const int PdfPageHeight = 792;
    private const int PdfTopOffset = 760;
    private const int PdfBottomMargin = 50;
    private const int PdfLeftMargin = 50;

    public Task<ExportedFileDto> ExportAsync(FrsDocumentDto document, string format, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var normalizedFormat = format.Trim().ToLowerInvariant();

        return normalizedFormat switch
        {
            "json" => Task.FromResult(BuildJson(document)),
            "markdown" or "md" => Task.FromResult(BuildMarkdown(document)),
            "excel" or "xlsx" => Task.FromResult(BuildExcelLike(document)),
            "word" or "doc" or "docx" => Task.FromResult(BuildDoc(document)),
            _ => Task.FromResult(BuildPdf(document))
        };
    }

    private static ExportedFileDto BuildJson(FrsDocumentDto document)
    {
        return new ExportedFileDto
        {
            FileName = $"{Sanitize(document.Title)}.json",
            ContentType = ContentTypes.Json,
            Content = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true }))
        };
    }

    private static ExportedFileDto BuildMarkdown(FrsDocumentDto document)
    {
        return new ExportedFileDto
        {
            FileName = $"{Sanitize(document.Title)}.md",
            ContentType = ContentTypes.Markdown,
            Content = Encoding.UTF8.GetBytes(document.GeneratedContent)
        };
    }

    private static ExportedFileDto BuildPdf(FrsDocumentDto document)
    {
        var pages = PaginatePdfLines(BuildPdfLines(document));
        var content = BuildPdfBytes(pages);

        return new ExportedFileDto
        {
            FileName = $"{Sanitize(document.Title)}.pdf",
            ContentType = ContentTypes.Pdf,
            Content = content
        };
    }

    private static ExportedFileDto BuildDoc(FrsDocumentDto document)
    {
        var builder = new StringBuilder();

        builder.AppendLine("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:w=\"urn:schemas-microsoft-com:office:word\" xmlns=\"http://www.w3.org/TR/REC-html40\">");
        builder.AppendLine("<head>");
        builder.AppendLine("<meta charset=\"utf-8\" />");
        builder.AppendLine($"<title>{WebUtility.HtmlEncode(document.Title)}</title>");
        builder.AppendLine("<style>");
        builder.AppendLine("body { font-family: Calibri, Arial, sans-serif; color: #1f2937; margin: 32px; }");
        builder.AppendLine("h1 { font-size: 24pt; margin: 0 0 8px; }");
        builder.AppendLine("h2 { font-size: 14pt; margin: 24px 0 8px; padding-bottom: 4px; border-bottom: 1px solid #d1d5db; }");
        builder.AppendLine("p.meta { color: #6b7280; font-size: 10pt; margin: 0 0 4px; }");
        builder.AppendLine("div.section { margin-bottom: 18px; }");
        builder.AppendLine("div.content, div.content p, div.content li { font-size: 11pt; line-height: 1.6; }");
        builder.AppendLine("pre { white-space: pre-wrap; font-family: Consolas, 'Courier New', monospace; font-size: 10pt; background: #f8fafc; border: 1px solid #e5e7eb; padding: 12px; }");
        builder.AppendLine("</style>");
        builder.AppendLine("</head>");
        builder.AppendLine("<body>");
        builder.AppendLine($"<h1>{WebUtility.HtmlEncode(document.Title)}</h1>");
        builder.AppendLine($"<p class=\"meta\">Version: {WebUtility.HtmlEncode(document.VersionNumber)}</p>");

        if (document.GeneratedOnUtc.HasValue)
        {
            builder.AppendLine($"<p class=\"meta\">Generated On: {document.GeneratedOnUtc.Value:yyyy-MM-dd HH:mm:ss} UTC</p>");
        }

        foreach (var section in document.Sections.OrderBy(section => section.SortOrder))
        {
            builder.AppendLine("<div class=\"section\">");
            builder.AppendLine($"<h2>{WebUtility.HtmlEncode(section.SectionTitle)}</h2>");
            builder.AppendLine("<div class=\"content\">");
            builder.AppendLine(ToDocHtml(section.Content));
            builder.AppendLine("</div>");
            builder.AppendLine("</div>");
        }

        builder.AppendLine("</body>");
        builder.AppendLine("</html>");

        return new ExportedFileDto
        {
            FileName = $"{Sanitize(document.Title)}.doc",
            ContentType = ContentTypes.Doc,
            Content = Encoding.UTF8.GetBytes(builder.ToString())
        };
    }

    private static ExportedFileDto BuildExcelLike(FrsDocumentDto document)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Section Key,Section Title,Content");

        foreach (var section in document.Sections.OrderBy(section => section.SortOrder))
        {
            builder.AppendLine($"\"{section.SectionKey}\",\"{section.SectionTitle}\",\"{section.Content.Replace("\"", "\"\"")}\"");
        }

        return new ExportedFileDto
        {
            FileName = $"{Sanitize(document.Title)}.xlsx",
            ContentType = ContentTypes.Excel,
            Content = Encoding.UTF8.GetBytes(builder.ToString())
        };
    }

    private static IReadOnlyList<IReadOnlyList<PdfLine>> PaginatePdfLines(IReadOnlyList<PdfLine> lines)
    {
        var pages = new List<IReadOnlyList<PdfLine>>();
        var currentPage = new List<PdfLine>();
        var currentHeight = 0;
        var availableHeight = PdfTopOffset - PdfBottomMargin;

        foreach (var line in lines)
        {
            if (currentPage.Count > 0 && currentHeight + line.Leading > availableHeight)
            {
                pages.Add(currentPage);
                currentPage = [];
                currentHeight = 0;
            }

            currentPage.Add(line);
            currentHeight += line.Leading;
        }

        if (currentPage.Count > 0)
        {
            pages.Add(currentPage);
        }

        return pages.Count == 0 ? [new List<PdfLine> { new("FRS Export", 18, 24) }] : pages;
    }

    private static IReadOnlyList<PdfLine> BuildPdfLines(FrsDocumentDto document)
    {
        var lines = new List<PdfLine>
        {
            new(AsPdfText(document.Title), 18, 24),
            new($"Version: {AsPdfText(document.VersionNumber)}", 11, 16)
        };

        if (document.GeneratedOnUtc.HasValue)
        {
            lines.Add(new($"Generated On: {document.GeneratedOnUtc.Value:yyyy-MM-dd HH:mm:ss} UTC", 11, 18));
        }
        else
        {
            lines.Add(new(string.Empty, 11, 18));
        }

        var orderedSections = document.Sections.OrderBy(section => section.SortOrder).ToList();

        if (orderedSections.Count == 0)
        {
            foreach (var wrappedLine in WrapTextLines(AsPdfText(document.GeneratedContent), 92))
            {
                lines.Add(new(wrappedLine, 11, 14));
            }

            return lines;
        }

        foreach (var section in orderedSections)
        {
            lines.Add(new(string.Empty, 11, 12));
            lines.Add(new(AsPdfText(section.SectionTitle), 14, 18));

            foreach (var wrappedLine in WrapTextLines(AsPdfText(section.Content), 92))
            {
                lines.Add(new(wrappedLine, 11, 14));
            }
        }

        return lines;
    }

    private static byte[] BuildPdfBytes(IReadOnlyList<IReadOnlyList<PdfLine>> pages)
    {
        var objects = new List<string>();
        var fontObjectNumber = 3 + (pages.Count * 2);

        objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
        objects.Add($"<< /Type /Pages /Kids [{string.Join(" ", Enumerable.Range(0, pages.Count).Select(index => $"{3 + (index * 2)} 0 R"))}] /Count {pages.Count} >>");

        for (var index = 0; index < pages.Count; index++)
        {
            var pageObjectNumber = 3 + (index * 2);
            var contentObjectNumber = pageObjectNumber + 1;

            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 {PdfPageHeight}] /Resources << /Font << /F1 {fontObjectNumber} 0 R >> >> /Contents {contentObjectNumber} 0 R >>");

            var pageContent = BuildPdfPageContent(pages[index]);
            objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(pageContent)} >>\nstream\n{pageContent}\nendstream");
        }

        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");

        var builder = new StringBuilder();
        builder.AppendLine("%PDF-1.4");

        var offsets = new List<int> { 0 };

        for (var index = 0; index < objects.Count; index++)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(builder.ToString()));
            builder.AppendLine($"{index + 1} 0 obj");
            builder.AppendLine(objects[index]);
            builder.AppendLine("endobj");
        }

        var xrefOffset = Encoding.ASCII.GetByteCount(builder.ToString());
        builder.AppendLine("xref");
        builder.AppendLine($"0 {objects.Count + 1}");
        builder.AppendLine("0000000000 65535 f ");

        for (var index = 1; index < offsets.Count; index++)
        {
            builder.AppendLine($"{offsets[index]:D10} 00000 n ");
        }

        builder.AppendLine("trailer");
        builder.AppendLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
        builder.AppendLine("startxref");
        builder.AppendLine(xrefOffset.ToString());
        builder.Append("%%EOF");

        return Encoding.ASCII.GetBytes(builder.ToString());
    }

    private static string BuildPdfPageContent(IReadOnlyList<PdfLine> lines)
    {
        var builder = new StringBuilder();
        builder.AppendLine("BT");
        builder.AppendLine($"/F1 {lines[0].FontSize} Tf");
        builder.AppendLine($"{PdfLeftMargin} {PdfTopOffset} Td");

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];

            if (index == 0)
            {
                if (!string.IsNullOrEmpty(line.Text))
                {
                    builder.AppendLine($"({EscapePdfText(line.Text)}) Tj");
                }

                continue;
            }

            builder.AppendLine($"/F1 {line.FontSize} Tf");
            builder.AppendLine($"0 -{line.Leading} Td");

            if (!string.IsNullOrEmpty(line.Text))
            {
                builder.AppendLine($"({EscapePdfText(line.Text)}) Tj");
            }
        }

        builder.Append("ET");
        return builder.ToString();
    }

    private static IEnumerable<string> WrapTextLines(string text, int maxCharactersPerLine)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            yield return string.Empty;
            yield break;
        }

        foreach (var paragraph in text.Replace("\r\n", "\n").Split('\n'))
        {
            var normalizedParagraph = paragraph.Trim();

            if (normalizedParagraph.Length == 0)
            {
                yield return string.Empty;
                continue;
            }

            var words = normalizedParagraph.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lineBuilder = new StringBuilder();

            foreach (var word in words)
            {
                if (lineBuilder.Length == 0)
                {
                    lineBuilder.Append(word);
                    continue;
                }

                if (lineBuilder.Length + word.Length + 1 > maxCharactersPerLine)
                {
                    yield return lineBuilder.ToString();
                    lineBuilder.Clear();
                    lineBuilder.Append(word);
                    continue;
                }

                lineBuilder.Append(' ');
                lineBuilder.Append(word);
            }

            if (lineBuilder.Length > 0)
            {
                yield return lineBuilder.ToString();
            }
        }
    }

    private static string ToDocHtml(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return "<p></p>";
        }

        var normalizedContent = content.Replace("\r\n", "\n").Trim();

        if (HtmlTagPattern().IsMatch(normalizedContent))
        {
            return normalizedContent;
        }

        return $"<p>{WebUtility.HtmlEncode(normalizedContent).Replace("\n", "<br />")}</p>";
    }

    private static string AsPdfText(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return string.Empty;
        }

        var decodedContent = WebUtility.HtmlDecode(content);
        var withoutTags = HtmlTagPattern().Replace(decodedContent, " ");
        var collapsedWhitespace = MultiWhitespacePattern().Replace(withoutTags, " ");

        return new string(collapsedWhitespace
            .Select(character => character <= 255 ? character : '?')
            .ToArray())
            .Trim();
    }

    private static string EscapePdfText(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
    }

    private static string Sanitize(string title)
    {
        return string.Join("_", title.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim('_');
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.Compiled)]
    private static partial Regex HtmlTagPattern();

    [GeneratedRegex("\\s{2,}", RegexOptions.Compiled)]
    private static partial Regex MultiWhitespacePattern();

    private sealed record PdfLine(string Text, int FontSize, int Leading);
}

using Q3.FRS.INTERFACE.Application;

namespace Q3.FRS.INTEGRATIONSERVICES.TemplateEngine;

public class TemplateEngineService : ITemplateEngineService
{
    public string MergeTemplate(string templateContent, IDictionary<string, string> replacements)
    {
        var content = templateContent;

        foreach (var replacement in replacements)
        {
            content = content.Replace($"{{{{{replacement.Key}}}}}", replacement.Value, StringComparison.OrdinalIgnoreCase);
        }

        return content;
    }
}

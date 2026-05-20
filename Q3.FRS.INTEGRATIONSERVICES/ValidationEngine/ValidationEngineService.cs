using System.Text;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Dynamic;

namespace Q3.FRS.INTEGRATIONSERVICES.ValidationEngine;

public class ValidationEngineService : IValidationEngineService
{
    public string BuildValidationDocumentation(IReadOnlyList<ValidationRuleDto> validationRules)
    {
        if (validationRules.Count == 0)
        {
            return "No validation rules are configured for this module.";
        }

        var builder = new StringBuilder();

        foreach (var rule in validationRules)
        {
            builder.AppendLine($"Rule Type: {rule.RuleType}");
            builder.AppendLine($"Expression: {rule.RuleExpression}");
            builder.AppendLine($"Severity: {rule.Severity}");
            builder.AppendLine($"Message: {rule.ErrorMessage}");
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }
}

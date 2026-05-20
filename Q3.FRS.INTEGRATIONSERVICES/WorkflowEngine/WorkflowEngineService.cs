using System.Text;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Dynamic;

namespace Q3.FRS.INTEGRATIONSERVICES.WorkflowEngine;

public class WorkflowEngineService : IWorkflowEngineService
{
    public string BuildWorkflowDocumentation(IReadOnlyList<WorkflowDto> workflows)
    {
        if (workflows.Count == 0)
        {
            return "No workflow configuration is available for this module.";
        }

        var builder = new StringBuilder();

        foreach (var workflow in workflows)
        {
            builder.AppendLine($"Workflow: {workflow.Name} ({workflow.VersionNumber})");
            builder.AppendLine(workflow.Description);

            foreach (var step in workflow.Steps.OrderBy(step => step.StepOrder))
            {
                builder.AppendLine($"- Step {step.StepOrder}: {step.StepName}");
                builder.AppendLine($"  Action: {step.ActionName}");
                builder.AppendLine($"  Conditions: {step.ConditionsJson}");
            }

            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }
}

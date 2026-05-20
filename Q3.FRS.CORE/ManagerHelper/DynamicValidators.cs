using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;
using FluentValidation;

namespace Q3.FRS.CORE.ManagerHelper;

public class ModuleUpsertValidator : AbstractValidator<ModuleUpsertDto>
{
    public ModuleUpsertValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public class ScreenUpsertValidator : AbstractValidator<ScreenUpsertDto>
{
    public ScreenUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.RoutePath).NotEmpty().MaximumLength(300);
    }
}

public class FieldDefinitionUpsertValidator : AbstractValidator<FieldDefinitionUpsertDto>
{
    public FieldDefinitionUpsertValidator()
    {
        RuleFor(x => x.ScreenId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Label).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DataType).NotEmpty().MaximumLength(100);
    }
}

public class ValidationRuleUpsertValidator : AbstractValidator<ValidationRuleUpsertDto>
{
    public ValidationRuleUpsertValidator()
    {
        RuleFor(x => x.RuleExpression).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ErrorMessage).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Severity).NotEmpty().MaximumLength(50);
    }
}

public class WorkflowUpsertValidator : AbstractValidator<WorkflowUpsertDto>
{
    public WorkflowUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleForEach(x => x.Steps).SetValidator(new WorkflowStepUpsertValidator());
    }
}

public class WorkflowStepUpsertValidator : AbstractValidator<WorkflowStepUpsertDto>
{
    public WorkflowStepUpsertValidator()
    {
        RuleFor(x => x.StepName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ActionName).NotEmpty().MaximumLength(150);
    }
}

public class FrsTemplateUpsertValidator : AbstractValidator<FrsTemplateUpsertDto>
{
    public FrsTemplateUpsertValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TemplateContent).NotEmpty();
    }
}

public class ApiDefinitionUpsertValidator : AbstractValidator<ApiDefinitionUpsertDto>
{
    public ApiDefinitionUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.HttpMethod).NotEmpty().MaximumLength(20);
        RuleFor(x => x.EndpointUrl).NotEmpty().MaximumLength(500);
    }
}

public class RouteMappingUpsertValidator : AbstractValidator<RouteMappingUpsertDto>
{
    public RouteMappingUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.RoutePath).NotEmpty().MaximumLength(500);
    }
}

public class DatabaseMappingUpsertValidator : AbstractValidator<DatabaseMappingUpsertDto>
{
    public DatabaseMappingUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.TableName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ColumnName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DataType).NotEmpty().MaximumLength(150);
    }
}

public class TechnicalNoteUpsertValidator : AbstractValidator<TechnicalNoteUpsertDto>
{
    public TechnicalNoteUpsertValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NoteType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Content).NotEmpty();
    }
}

public class CommentUpsertValidator : AbstractValidator<CommentUpsertDto>
{
    public CommentUpsertValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}

public class GenerateFrsRequestValidator : AbstractValidator<GenerateFrsRequestDto>
{
    public GenerateFrsRequestValidator()
    {
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
    }
}

public class ExportRequestValidator : AbstractValidator<ExportRequestDto>
{
    public ExportRequestValidator()
    {
        RuleFor(x => x.Format).NotEmpty().MaximumLength(20);
    }
}

using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.UTILITY.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Q3.FRS.API.Controllers;

[Route("api/v{version:apiVersion}/modules")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class ModulesController : CrudControllerBase<ModuleDto, ModuleUpsertDto, IModuleManager>
{
    public ModulesController(IModuleManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/features")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class FeaturesController : CrudControllerBase<FeatureDto, FeatureUpsertDto, IFeatureManager>
{
    public FeaturesController(IFeatureManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/screens")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class ScreensController : CrudControllerBase<ScreenDto, ScreenUpsertDto, IScreenManager>
{
    public ScreensController(IScreenManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/fields")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class FieldsController : CrudControllerBase<FieldDefinitionDto, FieldDefinitionUpsertDto, IFieldDefinitionManager>
{
    public FieldsController(IFieldDefinitionManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/validation-rules")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class ValidationRulesController : CrudControllerBase<ValidationRuleDto, ValidationRuleUpsertDto, IValidationRuleManager>
{
    public ValidationRulesController(IValidationRuleManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/workflows")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class WorkflowsController : CrudControllerBase<WorkflowDto, WorkflowUpsertDto, IWorkflowManager>
{
    public WorkflowsController(IWorkflowManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/templates")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class TemplatesController : CrudControllerBase<FrsTemplateDto, FrsTemplateUpsertDto, IFrsTemplateManager>
{
    public TemplatesController(IFrsTemplateManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/api-definitions")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class ApiDefinitionsController : CrudControllerBase<ApiDefinitionDto, ApiDefinitionUpsertDto, IApiDefinitionManager>
{
    public ApiDefinitionsController(IApiDefinitionManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/route-mappings")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class RouteMappingsController : CrudControllerBase<RouteMappingDto, RouteMappingUpsertDto, IRouteMappingManager>
{
    public RouteMappingsController(IRouteMappingManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/database-mappings")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class DatabaseMappingsController : CrudControllerBase<DatabaseMappingDto, DatabaseMappingUpsertDto, IDatabaseMappingManager>
{
    public DatabaseMappingsController(IDatabaseMappingManager manager) : base(manager) { }
}

[Route("api/v{version:apiVersion}/technical-notes")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer)]
public class TechnicalNotesController : CrudControllerBase<TechnicalNoteDto, TechnicalNoteUpsertDto, ITechnicalNoteManager>
{
    public TechnicalNotesController(ITechnicalNoteManager manager) : base(manager) { }
}

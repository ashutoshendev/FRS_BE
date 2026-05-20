using AutoMapper;
using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.DOMAIN.Enums;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.IntegrationServices;
using Q3.FRS.INTERFACE.Model.Auth;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;
using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.UTILITY.Constants;
using Q3.FRS.UTILITY.Helper;
using Microsoft.EntityFrameworkCore;

namespace Q3.FRS.CORE.Application;

public class ModuleManager : CrudManagerBase<Module, ModuleDto, ModuleUpsertDto>, IModuleManager
{
    public ModuleManager(IModuleRepository repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }
}

public class FeatureManager : CrudManagerBase<Feature, FeatureDto, FeatureUpsertDto>, IFeatureManager
{
    public FeatureManager(IGenericRepository<Feature> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<Feature>, IQueryable<Feature>>? Include =>
        query => query.Include(x => x.Module);
}

public class ScreenManager : CrudManagerBase<Screen, ScreenDto, ScreenUpsertDto>, IScreenManager
{
    public ScreenManager(IGenericRepository<Screen> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<Screen>, IQueryable<Screen>>? Include =>
        query => query.Include(x => x.Feature);
}

public class FieldDefinitionManager : CrudManagerBase<FieldDefinition, FieldDefinitionDto, FieldDefinitionUpsertDto>, IFieldDefinitionManager
{
    public FieldDefinitionManager(IGenericRepository<FieldDefinition> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }
}

public class ValidationRuleManager : CrudManagerBase<ValidationRule, ValidationRuleDto, ValidationRuleUpsertDto>, IValidationRuleManager
{
    public ValidationRuleManager(IGenericRepository<ValidationRule> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }
}

public class WorkflowManager : CrudManagerBase<Workflow, WorkflowDto, WorkflowUpsertDto>, IWorkflowManager
{
    public WorkflowManager(IGenericRepository<Workflow> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<Workflow>, IQueryable<Workflow>>? Include =>
        query => query.Include(x => x.Feature).Include(x => x.Steps).OrderBy(x => x.Name);

    public override async Task<WorkflowDto> CreateAsync(WorkflowUpsertDto request, CancellationToken cancellationToken = default)
    {
        var entity = Mapper.Map<Workflow>(request);
        entity.Steps = request.Steps
            .Select(Mapper.Map<WorkflowStep>)
            .OrderBy(step => step.StepOrder)
            .ToList();

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<WorkflowDto>(entity);
    }

    public override async Task<WorkflowDto> UpdateAsync(Guid id, WorkflowUpsertDto request, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Workflow with id '{id}' was not found.");

        Mapper.Map(request, entity);
        entity.Steps.Clear();

        foreach (var step in request.Steps.OrderBy(step => step.StepOrder))
        {
            entity.Steps.Add(Mapper.Map<WorkflowStep>(step));
        }

        Repository.Update(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<WorkflowDto>(entity);
    }
}

public class FrsTemplateManager : CrudManagerBase<FrsTemplate, FrsTemplateDto, FrsTemplateUpsertDto>, IFrsTemplateManager
{
    public FrsTemplateManager(IGenericRepository<FrsTemplate> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<FrsTemplate>, IQueryable<FrsTemplate>>? Include =>
        query => query.Include(x => x.Feature);
}

public class ApiDefinitionManager : CrudManagerBase<ApiDefinition, ApiDefinitionDto, ApiDefinitionUpsertDto>, IApiDefinitionManager
{
    public ApiDefinitionManager(IGenericRepository<ApiDefinition> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<ApiDefinition>, IQueryable<ApiDefinition>>? Include =>
        query => query.Include(x => x.Feature);
}

public class RouteMappingManager : CrudManagerBase<RouteMapping, RouteMappingDto, RouteMappingUpsertDto>, IRouteMappingManager
{
    public RouteMappingManager(IGenericRepository<RouteMapping> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<RouteMapping>, IQueryable<RouteMapping>>? Include =>
        query => query.Include(x => x.Feature);
}

public class DatabaseMappingManager : CrudManagerBase<DatabaseMapping, DatabaseMappingDto, DatabaseMappingUpsertDto>, IDatabaseMappingManager
{
    public DatabaseMappingManager(IGenericRepository<DatabaseMapping> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<DatabaseMapping>, IQueryable<DatabaseMapping>>? Include =>
        query => query.Include(x => x.Feature);
}

public class TechnicalNoteManager : CrudManagerBase<TechnicalNote, TechnicalNoteDto, TechnicalNoteUpsertDto>, ITechnicalNoteManager
{
    public TechnicalNoteManager(IGenericRepository<TechnicalNote> repository, IUnitOfWork unitOfWork, IMapper mapper)
        : base(repository, unitOfWork, mapper)
    {
    }

    protected override Func<IQueryable<TechnicalNote>, IQueryable<TechnicalNote>>? Include =>
        query => query.Include(x => x.Feature);
}

public class CommentManager : ICommentManager
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public CommentManager(
        ICommentRepository commentRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _commentRepository = commentRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CommentDto>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var comments = await _commentRepository.GetByDocumentAsync(documentId, cancellationToken);
        return _mapper.Map<IReadOnlyList<CommentDto>>(comments);
    }

    public async Task<CommentDto> CreateAsync(CommentUpsertDto request, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !Guid.TryParse(_currentUserService.UserId, out var userId))
        {
            throw new UnauthorizedAppException("Authenticated user context is required to add a comment.");
        }

        var entity = _mapper.Map<Comment>(request);
        entity.UserId = userId;

        await _commentRepository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CommentDto>(entity);
    }
}

public class NotificationManager : INotificationManager
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public NotificationManager(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMyUnreadAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !Guid.TryParse(_currentUserService.UserId, out var userId))
        {
            throw new UnauthorizedAppException("Authenticated user context is required to access notifications.");
        }

        var notifications = await _notificationRepository.GetUnreadByUserAsync(userId, cancellationToken);
        return _mapper.Map<IReadOnlyList<NotificationDto>>(notifications);
    }

    public async Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = await _notificationRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Notification with id '{id}' was not found.");

        notification.IsRead = true;
        notification.ReadOnUtc = DateTime.UtcNow;
        _notificationRepository.Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public class AttachmentManager : IAttachmentManager
{
    private readonly IGenericRepository<Attachment> _attachmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AttachmentManager(
        IGenericRepository<Attachment> attachmentRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _attachmentRepository = attachmentRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AttachmentDto>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var attachments = await _attachmentRepository.GetAllAsync(
            attachment => attachment.FrsDocumentId == documentId,
            cancellationToken: cancellationToken);

        return _mapper.Map<IReadOnlyList<AttachmentDto>>(attachments);
    }

    public async Task<AttachmentDto> CreateAsync(CreateAttachmentDto request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Attachment>(request);
        await _attachmentRepository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<AttachmentDto>(entity);
    }
}

public class MetadataManager : IMetadataManager
{
    private readonly IModuleRepository _moduleRepository;
    private readonly IMapper _mapper;

    public MetadataManager(IModuleRepository moduleRepository, IMapper mapper)
    {
        _moduleRepository = moduleRepository;
        _mapper = mapper;
    }

    public async Task<ModuleMetadataSnapshotDto> GetModuleMetadataAsync(Guid moduleId, IReadOnlyCollection<Guid>? featureIds = null, CancellationToken cancellationToken = default)
    {
        var module = await _moduleRepository.GetMetadataAggregateAsync(moduleId, cancellationToken)
            ?? throw new NotFoundException($"Module with id '{moduleId}' was not found.");

        var selectedFeatureIds = (featureIds ?? [])
            .Where(featureId => featureId != Guid.Empty)
            .Distinct()
            .ToHashSet();

        var hasFeatureSelection = selectedFeatureIds.Count > 0;
        var availableFeatures = module.Features.OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToList();

        if (hasFeatureSelection)
        {
            var availableFeatureIds = availableFeatures.Select(feature => feature.Id).ToHashSet();
            var unknownFeatureIds = selectedFeatureIds.Where(featureId => !availableFeatureIds.Contains(featureId)).ToList();

            if (unknownFeatureIds.Count > 0)
            {
                throw new NotFoundException("One or more selected features do not belong to the chosen module.");
            }
        }

        static bool IncludeByFeature(Guid? featureId, bool hasSelection, IReadOnlySet<Guid> selectedIds)
        {
            return !hasSelection || !featureId.HasValue || selectedIds.Contains(featureId.Value);
        }

        var screens = module.Screens
            .Where(screen => IncludeByFeature(screen.FeatureId, hasFeatureSelection, selectedFeatureIds))
            .OrderBy(screen => screen.SortOrder)
            .ThenBy(screen => screen.Name)
            .ToList();

        var screenIds = screens.Select(screen => screen.Id).ToHashSet();
        var fields = screens
            .SelectMany(screen => screen.Fields)
            .OrderBy(field => field.SortOrder)
            .ThenBy(field => field.Name)
            .ToList();
        var fieldIds = fields.Select(field => field.Id).ToHashSet();

        var validationRules = module.ValidationRules
            .Where(rule =>
                IncludeByFeature(rule.FeatureId, hasFeatureSelection, selectedFeatureIds) &&
                (!rule.ScreenId.HasValue || screenIds.Contains(rule.ScreenId.Value)) &&
                (!rule.FieldDefinitionId.HasValue || fieldIds.Contains(rule.FieldDefinitionId.Value)))
            .OrderBy(rule => rule.RuleType)
            .ThenBy(rule => rule.ErrorMessage)
            .ToList();

        var workflows = module.Workflows
            .Where(workflow => IncludeByFeature(workflow.FeatureId, hasFeatureSelection, selectedFeatureIds))
            .OrderBy(workflow => workflow.Name)
            .ToList();

        var apiDefinitions = module.ApiDefinitions
            .Where(apiDefinition => IncludeByFeature(apiDefinition.FeatureId, hasFeatureSelection, selectedFeatureIds))
            .OrderBy(apiDefinition => apiDefinition.Name)
            .ToList();

        var routeMappings = module.RouteMappings
            .Where(route =>
                IncludeByFeature(route.FeatureId, hasFeatureSelection, selectedFeatureIds) &&
                (!route.ScreenId.HasValue || screenIds.Contains(route.ScreenId.Value)))
            .OrderBy(route => route.RoutePath)
            .ToList();

        var databaseMappings = module.DatabaseMappings
            .Where(mapping => IncludeByFeature(mapping.FeatureId, hasFeatureSelection, selectedFeatureIds))
            .OrderBy(mapping => mapping.TableName)
            .ThenBy(mapping => mapping.ColumnName)
            .ToList();

        var technicalNotes = module.TechnicalNotes
            .Where(note => IncludeByFeature(note.FeatureId, hasFeatureSelection, selectedFeatureIds))
            .OrderBy(note => note.Sequence)
            .ThenBy(note => note.Title)
            .ToList();

        var selectedFeatures = hasFeatureSelection
            ? availableFeatures.Where(feature => selectedFeatureIds.Contains(feature.Id)).ToList()
            : availableFeatures;

        return new ModuleMetadataSnapshotDto
        {
            ModuleId = module.Id,
            ModuleCode = module.Code,
            ModuleName = module.Name,
            ModuleDescription = module.Description,
            DomainName = module.DomainName,
            SelectedFeatureIds = hasFeatureSelection ? selectedFeatureIds.ToList() : [],
            Features = _mapper.Map<IReadOnlyList<FeatureDto>>(selectedFeatures),
            Screens = _mapper.Map<IReadOnlyList<ScreenDto>>(screens),
            Fields = _mapper.Map<IReadOnlyList<FieldDefinitionDto>>(fields),
            ValidationRules = _mapper.Map<IReadOnlyList<ValidationRuleDto>>(validationRules),
            Workflows = _mapper.Map<IReadOnlyList<WorkflowDto>>(workflows),
            ApiDefinitions = _mapper.Map<IReadOnlyList<ApiDefinitionDto>>(apiDefinitions),
            RouteMappings = _mapper.Map<IReadOnlyList<RouteMappingDto>>(routeMappings),
            DatabaseMappings = _mapper.Map<IReadOnlyList<DatabaseMappingDto>>(databaseMappings),
            TechnicalNotes = _mapper.Map<IReadOnlyList<TechnicalNoteDto>>(technicalNotes)
        };
    }
}

public class AuthManager : IAuthManager
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IGenericRepository<UserRole> _userRoleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthManager(
        IGenericRepository<User> userRepository,
        IGenericRepository<Role> roleRepository,
        IGenericRepository<UserRole> userRoleRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.AnyAsync(
                user => user.UserName == request.UserName || user.Email == request.Email,
                cancellationToken))
        {
            throw new ConflictException("User with the same username or email already exists.");
        }

        var roles = await _roleRepository.GetAllAsync(
            role => role.Name == ApplicationRoles.Developer,
            cancellationToken: cancellationToken);

        var user = new User
        {
            UserName = request.UserName,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PasswordHash = _passwordHasher.HashPassword(request.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);

        foreach (var role in roles)
        {
            await _userRoleRepository.AddAsync(
                new UserRole
                {
                    UserId = user.Id,
                    RoleId = role.Id
                },
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildAuthResponse(user, roles.Select(role => role.Name).ToList());
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = (await _userRepository.GetAllAsync(
                user => user.UserName == request.UserNameOrEmail || user.Email == request.UserNameOrEmail,
                include: query => query,
                cancellationToken: cancellationToken))
            .FirstOrDefault()
            ?? throw new UnauthorizedAppException("Invalid username/email or password.");

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("Invalid username/email or password.");
        }

        var userRoles = await _userRoleRepository.GetAllAsync(
            userRole => userRole.UserId == user.Id,
            cancellationToken: cancellationToken);

        var roleIds = userRoles.Select(userRole => userRole.RoleId).ToHashSet();
        var roles = await _roleRepository.GetAllAsync(role => roleIds.Contains(role.Id), cancellationToken: cancellationToken);

        return BuildAuthResponse(user, roles.Select(role => role.Name).ToList());
    }

    private AuthResponseDto BuildAuthResponse(User user, IReadOnlyList<string> roles)
    {
        var expiresOnUtc = DateTime.UtcNow.AddHours(8);

        return new AuthResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = roles,
            ExpiresOnUtc = expiresOnUtc,
            AccessToken = _jwtTokenGenerator.GenerateToken(user, roles, expiresOnUtc)
        };
    }
}

public class FrsDocumentManager : IFrsDocumentManager
{
    private readonly IFrsDocumentRepository _frsDocumentRepository;
    private readonly IGenericRepository<FrsDocumentFeature> _documentFeatureRepository;
    private readonly IGenericRepository<FrsTemplate> _templateRepository;
    private readonly IGenericRepository<FrsSection> _sectionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMetadataManager _metadataManager;
    private readonly IFrsBuilderService _frsBuilderService;
    private readonly IMapper _mapper;

    public FrsDocumentManager(
        IFrsDocumentRepository frsDocumentRepository,
        IGenericRepository<FrsDocumentFeature> documentFeatureRepository,
        IGenericRepository<FrsTemplate> templateRepository,
        IGenericRepository<FrsSection> sectionRepository,
        IUnitOfWork unitOfWork,
        IMetadataManager metadataManager,
        IFrsBuilderService frsBuilderService,
        IMapper mapper)
    {
        _frsDocumentRepository = frsDocumentRepository;
        _documentFeatureRepository = documentFeatureRepository;
        _templateRepository = templateRepository;
        _sectionRepository = sectionRepository;
        _unitOfWork = unitOfWork;
        _metadataManager = metadataManager;
        _frsBuilderService = frsBuilderService;
        _mapper = mapper;
    }

    public async Task<PagedResult<FrsDocumentDto>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default)
    {
        var pagedDocuments = await _frsDocumentRepository.GetPagedAsync(request, cancellationToken: cancellationToken);

        return new PagedResult<FrsDocumentDto>
        {
            Items = _mapper.Map<IReadOnlyList<FrsDocumentDto>>(pagedDocuments.Items),
            PageNumber = pagedDocuments.PageNumber,
            PageSize = pagedDocuments.PageSize,
            TotalRecords = pagedDocuments.TotalRecords,
            TotalPages = pagedDocuments.TotalPages
        };
    }

    public async Task<FrsDocumentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _frsDocumentRepository.GetDetailedAsync(id, cancellationToken)
            ?? throw new NotFoundException($"FRS document with id '{id}' was not found.");

        return _mapper.Map<FrsDocumentDto>(entity);
    }

    public async Task<FrsDocumentDto> GenerateAsync(GenerateFrsRequestDto request, CancellationToken cancellationToken = default)
    {
        var metadata = await _metadataManager.GetModuleMetadataAsync(request.ModuleId, request.FeatureIds, cancellationToken);
        var template = request.TemplateId.HasValue
            ? _mapper.Map<FrsTemplateDto>(await _templateRepository.GetByIdAsync(request.TemplateId.Value, cancellationToken))
            : null;

        var generatedDocument = await _frsBuilderService.BuildAsync(metadata, template, request, cancellationToken);

        var entity = new FrsDocument
        {
            ModuleId = request.ModuleId,
            FrsTemplateId = request.TemplateId,
            Title = generatedDocument.Title,
            VersionNumber = generatedDocument.VersionNumber,
            Status = FrsDocumentStatus.Generated,
            GeneratedContent = generatedDocument.GeneratedContent,
            GeneratedOnUtc = DateTime.UtcNow
        };

        await _frsDocumentRepository.AddAsync(entity, cancellationToken);

        foreach (var featureId in request.FeatureIds.Where(featureId => featureId != Guid.Empty).Distinct())
        {
            await _documentFeatureRepository.AddAsync(
                new FrsDocumentFeature
                {
                    FrsDocumentId = entity.Id,
                    FeatureId = featureId
                },
                cancellationToken);
        }

        foreach (var section in generatedDocument.Sections.OrderBy(section => section.SortOrder))
        {
            await _sectionRepository.AddAsync(
                new FrsSection
                {
                    FrsDocumentId = entity.Id,
                    SectionKey = section.SectionKey,
                    SectionTitle = section.Title,
                    Content = section.Content,
                    SortOrder = section.SortOrder
                },
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var savedDocument = await _frsDocumentRepository.GetDetailedAsync(entity.Id, cancellationToken)
            ?? entity;

        return _mapper.Map<FrsDocumentDto>(savedDocument);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _frsDocumentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"FRS document with id '{id}' was not found.");

        document.IsDeleted = true;
        document.IsActive = false;
        _frsDocumentRepository.Update(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public class ExportManager : IExportManager
{
    private readonly IFrsDocumentManager _frsDocumentManager;
    private readonly IExportEngineService _exportEngineService;

    public ExportManager(IFrsDocumentManager frsDocumentManager, IExportEngineService exportEngineService)
    {
        _frsDocumentManager = frsDocumentManager;
        _exportEngineService = exportEngineService;
    }

    public async Task<ExportedFileDto> ExportDocumentAsync(Guid documentId, ExportRequestDto request, CancellationToken cancellationToken = default)
    {
        var document = await _frsDocumentManager.GetByIdAsync(documentId, cancellationToken);
        return await _exportEngineService.ExportAsync(document, request.Format, cancellationToken);
    }
}

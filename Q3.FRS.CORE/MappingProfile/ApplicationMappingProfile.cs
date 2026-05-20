using AutoMapper;
using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;

namespace Q3.FRS.CORE.MappingProfile;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Module, ModuleDto>().ReverseMap();
        CreateMap<ModuleUpsertDto, Module>();

        CreateMap<Feature, FeatureDto>()
            .ForMember(dest => dest.ModuleCode, opt => opt.MapFrom(src => src.Module != null ? src.Module.Code : string.Empty))
            .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.Module != null ? src.Module.Name : string.Empty));
        CreateMap<FeatureUpsertDto, Feature>();

        CreateMap<Screen, ScreenDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<ScreenUpsertDto, Screen>();

        CreateMap<FieldDefinition, FieldDefinitionDto>()
            .ForMember(dest => dest.ControlType, opt => opt.MapFrom(src => src.ControlType.ToString()));
        CreateMap<FieldDefinitionUpsertDto, FieldDefinition>()
            .ForMember(dest => dest.ControlType, opt => opt.MapFrom(src => src.ControlType));

        CreateMap<ValidationRule, ValidationRuleDto>()
            .ForMember(dest => dest.RuleType, opt => opt.MapFrom(src => src.RuleType.ToString()));
        CreateMap<ValidationRuleUpsertDto, ValidationRule>()
            .ForMember(dest => dest.RuleType, opt => opt.MapFrom(src => src.RuleType));

        CreateMap<Workflow, WorkflowDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<WorkflowUpsertDto, Workflow>();
        CreateMap<WorkflowStep, WorkflowStepDto>();
        CreateMap<WorkflowStepUpsertDto, WorkflowStep>();

        CreateMap<FrsTemplate, FrsTemplateDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<FrsTemplateUpsertDto, FrsTemplate>();

        CreateMap<ApiDefinition, ApiDefinitionDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<ApiDefinitionUpsertDto, ApiDefinition>();

        CreateMap<RouteMapping, RouteMappingDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<RouteMappingUpsertDto, RouteMapping>();

        CreateMap<DatabaseMapping, DatabaseMappingDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<DatabaseMappingUpsertDto, DatabaseMapping>();

        CreateMap<TechnicalNote, TechnicalNoteDto>()
            .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Feature != null ? src.Feature.Name : string.Empty));
        CreateMap<TechnicalNoteUpsertDto, TechnicalNote>();

        CreateMap<Comment, CommentDto>().ReverseMap();
        CreateMap<CommentUpsertDto, Comment>();

        CreateMap<Notification, NotificationDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

        CreateMap<Attachment, AttachmentDto>().ReverseMap();
        CreateMap<CreateAttachmentDto, Attachment>();

        CreateMap<FrsSection, FrsSectionDto>().ReverseMap();
        CreateMap<FrsDocument, FrsDocumentDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.FeatureIds, opt => opt.MapFrom(src => src.FrsDocumentFeatures.Select(feature => feature.FeatureId)))
            .ForMember(dest => dest.Features, opt => opt.MapFrom(src => src.FrsDocumentFeatures.Where(feature => feature.Feature != null).Select(feature => feature.Feature!)));
    }
}

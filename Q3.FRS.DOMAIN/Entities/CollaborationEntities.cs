using Q3.FRS.DOMAIN.Common;
using Q3.FRS.DOMAIN.Enums;

namespace Q3.FRS.DOMAIN.Entities;

public class Comment : BaseEntity
{
    public Guid? FrsDocumentId { get; set; }

    public Guid? ModuleId { get; set; }

    public Guid UserId { get; set; }

    public Guid? ParentCommentId { get; set; }

    public string Content { get; set; } = string.Empty;

    public bool IsResolved { get; set; }

    public FrsDocument? FrsDocument { get; set; }

    public Module? Module { get; set; }

    public User? User { get; set; }

    public Comment? ParentComment { get; set; }

    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}

public class Attachment : BaseEntity
{
    public Guid? FrsDocumentId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public Guid? UploadedByUserId { get; set; }

    public FrsDocument? FrsDocument { get; set; }
}

public class AuditLog : BaseEntity
{
    public string EntityName { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string ChangesJson { get; set; } = string.Empty;

    public string PerformedBy { get; set; } = string.Empty;

    public DateTime PerformedOnUtc { get; set; } = DateTime.UtcNow;
}

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadOnUtc { get; set; }

    public User? User { get; set; }
}

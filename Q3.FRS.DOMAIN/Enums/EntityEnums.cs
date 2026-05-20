namespace Q3.FRS.DOMAIN.Enums;

public enum FrsDocumentStatus
{
    Draft = 1,
    Generated = 2,
    Approved = 3,
    Published = 4,
    Archived = 5
}

public enum ValidationRuleType
{
    Required = 1,
    Length = 2,
    Range = 3,
    Regex = 4,
    Custom = 5
}

public enum FieldControlType
{
    TextBox = 1,
    TextArea = 2,
    Number = 3,
    Dropdown = 4,
    Checkbox = 5,
    Radio = 6,
    DatePicker = 7,
    FileUpload = 8
}

public enum NotificationType
{
    Information = 1,
    Warning = 2,
    ActionRequired = 3,
    Approval = 4
}

public enum ExportFormat
{
    Pdf = 1,
    Word = 2,
    Excel = 3,
    Json = 4,
    Markdown = 5
}

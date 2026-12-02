namespace SharedCookbook.Application.Common.Security;

/// <summary>
/// Omits this property from mediator request logs.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class RedactLogAttribute : Attribute;

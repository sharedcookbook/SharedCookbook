using SharedCookbook.Application.Common.Security;

namespace SharedCookbook.Application.Common.Behaviours;

internal static class RequestLog
{
    internal const string Redacted = "[redacted]";

    internal static IReadOnlyDictionary<string, object?> For(object request)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var property in request.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.GetMethod is null || property.GetIndexParameters().Length > 0)
                continue;

            values[property.Name] = property.IsDefined(typeof(RedactLogAttribute), inherit: false)
                ? Redacted
                : property.GetValue(request);
        }

        return values;
    }
}

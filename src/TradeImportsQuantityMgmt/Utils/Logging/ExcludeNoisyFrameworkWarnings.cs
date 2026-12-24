using Serilog.Core;
using Serilog.Events;

namespace TradeImportsQuantityMgmt.Utils.Logging;

/// <summary>
/// Drops known, expected startup warnings emitted by the ASP.NET Core framework when running
/// in a CDP container. They are not actionable for this service:
/// <list type="bullet">
/// <item>Kestrel: the platform sets ASPNETCORE_URLS, which overrides the base image's HTTP_PORTS.</item>
/// <item>DataProtection: keys are kept in the container's file system, unencrypted. The service
/// does not rely on data protection surviving a container restart.</item>
/// </list>
/// </summary>
public class ExcludeNoisyFrameworkWarnings : ILogEventFilter
{
    private static readonly string[] s_messageTemplatePrefixes =
    [
        "Overriding HTTP_PORTS",
        "No XML encryptor configured",
        "Storing keys in a directory",
    ];

    public bool IsEnabled(LogEvent logEvent)
    {
        if (logEvent.Level != LogEventLevel.Warning || !IsMicrosoftSource(logEvent))
            return true;

        var template = logEvent.MessageTemplate.Text;

        return !s_messageTemplatePrefixes.Any(prefix => template.StartsWith(prefix, StringComparison.Ordinal));
    }

    private static bool IsMicrosoftSource(LogEvent logEvent) =>
        logEvent.Properties.TryGetValue(Constants.SourceContextPropertyName, out var value)
        && value is ScalarValue { Value: string source }
        && source.StartsWith("Microsoft.", StringComparison.Ordinal);
}

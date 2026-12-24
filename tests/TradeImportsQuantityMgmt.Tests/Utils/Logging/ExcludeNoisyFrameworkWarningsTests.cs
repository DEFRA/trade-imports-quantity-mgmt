using AwesomeAssertions;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using TradeImportsQuantityMgmt.Utils.Logging;

namespace TradeImportsQuantityMgmt.Tests.Utils.Logging;

public class ExcludeNoisyFrameworkWarningsTests
{
    private readonly MessageTemplateParser _parser = new();
    private readonly ExcludeNoisyFrameworkWarnings _filter = new();

    private LogEvent CreateLogEvent(LogEventLevel level, string sourceContext, string template) =>
        new(
            DateTimeOffset.UtcNow,
            level,
            null,
            _parser.Parse(template),
            [new LogEventProperty(Constants.SourceContextPropertyName, new ScalarValue(sourceContext))]
        );

    [Theory]
    [InlineData(
        "Microsoft.AspNetCore.Server.Kestrel",
        "Overriding HTTP_PORTS '{http}' and HTTPS_PORTS '{https}'. Binding to values defined by URLS instead '{urls}'."
    )]
    [InlineData(
        "Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager",
        "No XML encryptor configured. Key {KeyId:B} may be persisted to storage in unencrypted form."
    )]
    [InlineData(
        "Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository",
        "Storing keys in a directory '{path}' that may not be persisted outside of the container."
    )]
    public void IsEnabled_ReturnsFalse_ForKnownFrameworkWarnings(string source, string template)
    {
        _filter.IsEnabled(CreateLogEvent(LogEventLevel.Warning, source, template)).Should().BeFalse();
    }

    [Fact]
    public void IsEnabled_ReturnsTrue_ForOtherFrameworkWarnings()
    {
        var evt = CreateLogEvent(LogEventLevel.Warning, "Microsoft.AspNetCore.Server.Kestrel", "Heartbeat took longer");

        _filter.IsEnabled(evt).Should().BeTrue();
    }

    [Fact]
    public void IsEnabled_ReturnsTrue_WhenSameMessageComesFromApplicationCode()
    {
        var evt = CreateLogEvent(LogEventLevel.Warning, "TradeImportsQuantityMgmt.Something", "Overriding HTTP_PORTS");

        _filter.IsEnabled(evt).Should().BeTrue();
    }

    [Fact]
    public void IsEnabled_ReturnsTrue_ForNonWarningLevels()
    {
        var evt = CreateLogEvent(LogEventLevel.Error, "Microsoft.AspNetCore.Server.Kestrel", "Overriding HTTP_PORTS");

        _filter.IsEnabled(evt).Should().BeTrue();
    }
}

using System.Diagnostics.CodeAnalysis;
using Elastic.Serilog.Enrichers.Web;
using Serilog;
using TradeImportsQuantityMgmt.Utils.Auditing;

namespace TradeImportsQuantityMgmt.Utils.Logging;

public static class CdpLogging
{
    [ExcludeFromCodeCoverage]
    public static void Configuration(HostBuilderContext ctx, LoggerConfiguration config)
    {
        var httpAccessor = ctx.Configuration.Get<HttpContextAccessor>();
        var traceIdHeader = ctx.Configuration.GetValue<string>("TraceHeader");

        var mainLogger = new LoggerConfiguration()
            .ReadFrom.Configuration(ctx.Configuration)
            .Enrich.WithEcsHttpContext(httpAccessor!)
            .Enrich.FromLogContext()
            .Filter.With<AuditLogger.Filters.ExcludeAuditEvents>()
            .Filter.With<ExcludeNoisyFrameworkWarnings>()
            .CreateLogger();

        if (traceIdHeader != null)
        {
            config.Enrich.WithCorrelationId(traceIdHeader);
            config.Enrich.WithTraceId(traceIdHeader);
        }

        var auditLogger = AuditLogger.CreateAuditLogger();

        config.WriteTo.Logger(mainLogger).WriteTo.Logger(auditLogger);
    }
}

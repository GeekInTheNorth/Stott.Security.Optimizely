using System;

namespace OptimizelyTwelveTest.Features.UiTest;

public sealed class SeedViolationModel
{
    public string BlockedUri { get; set; } = string.Empty;

    public string ViolatedDirective { get; set; } = string.Empty;

    public DateTime LastReported { get; set; }

    public string AppId { get; set; }

    public string HostName { get; set; }

    public int? Instances { get; set; }
}

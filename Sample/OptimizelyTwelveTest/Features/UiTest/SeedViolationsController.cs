using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Stott.Security.Optimizely.Entities;

namespace OptimizelyTwelveTest.Features.UiTest;

public class SeedViolationsController(ICspDataContext context) : Controller
{
    /// <summary>
    /// Seeds CSP violation reports with explicit LastReported values for UI tests.
    /// The public reporting endpoint always stamps the current time, so back-dated
    /// violations can only be created through this endpoint.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    [Route("/ui-tests/seed-violations")]
    public async Task<IActionResult> Seed([FromBody] List<SeedViolationModel> violations)
    {
        if (violations is not { Count: > 0 })
        {
            return BadRequest("At least one violation must be supplied.");
        }

        foreach (var violation in violations)
        {
            context.CspViolations.Add(new CspViolationSummary
            {
                Id = Guid.NewGuid(),
                BlockedUri = violation.BlockedUri,
                ViolatedDirective = violation.ViolatedDirective,
                // Global violations are stored with a null SiteId and HostName on CMS 12.
                SiteId = violation.SiteId == Guid.Empty ? null : violation.SiteId,
                HostName = string.IsNullOrWhiteSpace(violation.HostName) ? null : violation.HostName,
                LastReported = violation.LastReported,
                Instances = violation.Instances ?? 1
            });
        }

        await context.SaveChangesAsync();

        return Ok();
    }
}

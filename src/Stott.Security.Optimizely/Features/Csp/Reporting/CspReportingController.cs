using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using EPiServer.Web;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using Newtonsoft.Json;

using Stott.Security.Optimizely.Common;
using Stott.Security.Optimizely.Extensions;
using Stott.Security.Optimizely.Features.Csp.AllowList;
using Stott.Security.Optimizely.Features.Csp.Reporting.Models;
using Stott.Security.Optimizely.Features.Csp.Reporting.Service;
using Stott.Security.Optimizely.Features.Csp.Settings.Service;

namespace Stott.Security.Optimizely.Features.Csp.Reporting;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize(Policy = CspConstants.AuthorizationPolicy)]
[Route("/stott.security.optimizely/api/[controller]")]
public sealed class CspReportingController : BaseController
{
    private readonly ICspViolationReportService _service;

    private readonly IAllowListService _allowListService;

    private readonly ICspSettingsService _settingsService;

    private readonly ILogger<CspReportingController> _logger;

    public CspReportingController(
        ICspViolationReportService service,
        IAllowListService allowListService,
        ICspSettingsService settingsService,
        ILogger<CspReportingController> logger)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _allowListService = allowListService ?? throw new ArgumentNullException(nameof(allowListService));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        _logger = logger;
    }

    [HttpOptions("reporttoviolation")]
    [AllowAnonymous]
    public IActionResult ReportToViolationOptions()
    {
        Response.Headers.Append("Allow", "POST, OPTIONS");
        Response.Headers.Append("Accept", "application/reports+json, application/csp-report");

        return Ok();
    }

    [HttpPost("reporttoviolation")]
    [AllowAnonymous]
    [Consumes("application/reports+json", "application/csp-report")]
    public async Task<IActionResult> ReportToViolation()
    {
        try
        {
            var siteId = SiteDefinition.Current?.Id;
            var hostName = Request.Host.Value.GetSanitizedHostDomain();

            var currentSettings = await _settingsService.GetAsync(siteId, hostName);
            if (currentSettings is not { IsEnabled: true, UseInternalReporting: true })
            {
                return Ok("CSP Report has not been retained.");
            }

            var requestBody = await GetBody();
            var reports = new List<ReportToWrapper>();
            var contentType = Request.Headers.TryGetValue("Content-Type", out var values) ? values.ToString() : string.Empty;
            if (string.Equals(contentType, "application/csp-report", StringComparison.OrdinalIgnoreCase))
            {
                var report = JsonConvert.DeserializeObject<ReportToWrapper>(requestBody);
                if (report != null)
                {
                    reports.Add(report);
                }
            }
            else if (string.Equals(contentType, "application/reports+json", StringComparison.OrdinalIgnoreCase))
            {
                var reportList = JsonConvert.DeserializeObject<List<ReportToWrapper>>(requestBody);
                if (reportList is { Count: > 0 })
                {
                    reports.AddRange(reportList);
                }
            }

            if (reports is not { Count: > 0 })
            {
                return Ok();
            }

            foreach (var report in reports)
            {
                await ProcessReport(report.CspReport, siteId, hostName);
            }

            return Ok();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "{LogPrefix} Failed to save CSP Report.", CspConstants.LogPrefix);
            throw;
        }
    }

    [HttpGet]
    [Route("[action]")]
    public async Task<IActionResult> ReportSummary(string? source, string? directive, Guid? siteId, string? hostName)
    {
        try
        {
            var reportDate = DateTime.Today.AddDays(0 - CspConstants.LogRetentionDays);
            var model = await _service.GetReportAsync(source, directive, reportDate, siteId, hostName.GetSanitizedHostDomain());

            return CreateSuccessJson(model);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "{LogPrefix} Failed to retrieve CSP Report.", CspConstants.LogPrefix);
            throw;
        }
    }

    [HttpDelete]
    [Route("[action]")]
    public async Task<IActionResult> DeleteReports(DateTime? beforeDate)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Reports are deleted "on or before" the supplied date, so include the whole of that day.
            var threshold = beforeDate.HasValue
                ? beforeDate.Value.Date.AddDays(1).AddTicks(-1)
                : DateTime.Today.AddDays(0 - CspConstants.LogRetentionDays);

            var deletedCount = await _service.DeleteAsync(threshold);

            return CreateSuccessJson(new { DeletedCount = deletedCount });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "{LogPrefix} Failed to delete CSP Reports.", CspConstants.LogPrefix);
            throw;
        }
    }

    private async Task ProcessReport(ICspReport report, Guid? siteId, string? hostName)
    {
        await _service.SaveAsync(report, siteId, hostName);

        var isOnAllowList = await _allowListService.IsOnAllowListAsync(report.BlockedUri, report.ViolatedDirective, siteId, hostName);
        if (isOnAllowList)
        {
            await _allowListService.AddFromAllowListToCspAsync(report.BlockedUri, report.ViolatedDirective, siteId, hostName);
        }
    }
}
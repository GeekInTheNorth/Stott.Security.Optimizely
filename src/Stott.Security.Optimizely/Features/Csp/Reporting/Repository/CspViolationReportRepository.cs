namespace Stott.Security.Optimizely.Features.Csp.Reporting.Repository;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using Stott.Security.Optimizely.Entities;
using Stott.Security.Optimizely.Features.Csp.Reporting;

internal sealed class CspViolationReportRepository(Lazy<IStottSecurityDataContext> context) : ICspViolationReportRepository
{
    // Common Table Expressions allow us to update just the first row found
    // So should multiple row exist for the same combination, only one will be updated.
    // Preventing duplication of statistics.
    // By using SQL, we can potentially perform one trip to the DB instead of two.
    private const string UpdateSql =
        @"WITH UpdateList_CTE AS
              (
                SELECT TOP 1 *
                FROM [tbl_StottV7_CspViolationSummary]
                WHERE [BlockedUri] = @blockedUri
                  AND [ViolatedDirective] = @violatedDirective
                  AND [AppId] = @appId
                  AND [HostName] = @hostName
                ORDER BY [LastReported] DESC
              )
              UPDATE UpdateList_CTE
                 SET [Instances] = [Instances] + 1,
                     [LastReported] = @lastReported;";

    // By using SQL, we don't have to load records we want to delete, reducing the trips to the DB.
    private const string DeleteSql = "DELETE FROM [tbl_StottV7_CspViolationSummary] WHERE [LastReported] <= @threshold";

    public async Task SaveAsync(string blockedUri, string violatedDirective, string? appId, string? hostName)
    {
        if (string.IsNullOrWhiteSpace(blockedUri) || string.IsNullOrWhiteSpace(violatedDirective))
        {
            return;
        }

        var sanitizedAppId = appId ?? string.Empty;
        var sanitizedHostName = hostName ?? string.Empty;

        var lastReportedParameter = new SqlParameter("@lastReported", DateTime.UtcNow);
        var blockedUriParameter = new SqlParameter("@blockedUri", blockedUri);
        var violatedDirctiveParameter = new SqlParameter("@violatedDirective", violatedDirective);
        var appIdParameter = new SqlParameter("@appId", sanitizedAppId);
        var hostNameParameter = new SqlParameter("@hostName", sanitizedHostName);

        var itemsUpdated = await context.Value.ExecuteSqlAsync(UpdateSql, lastReportedParameter, blockedUriParameter, violatedDirctiveParameter, appIdParameter, hostNameParameter);
        if (itemsUpdated == 0)
        {
            // No record existed to be updated for this violation, so create it.
            context.Value.CspViolations.Add(new CspViolationSummary
            {
                LastReported = DateTime.UtcNow,
                BlockedUri = blockedUri,
                ViolatedDirective = violatedDirective,
                AppId = sanitizedAppId,
                HostName = sanitizedHostName,
                Instances = 1,
            });

            await context.Value.SaveChangesAsync();
        }
    }

    public async Task<IList<ViolationReportSummary>> GetReportAsync(string? source, string? directive, DateTime threshold, string? appId, string? hostName)
    {
        var query = context.Value.CspViolations.AsNoTracking().AsQueryable();

        // Filter by site context using tiered matching:
        // - Always include global records (AppId is null or empty)
        // - Include app-level records when appId is provided
        // - Include host-specific records when both appId and hostName are provided
        if (!string.IsNullOrWhiteSpace(appId) && !string.IsNullOrWhiteSpace(hostName))
        {
            query = query.Where(x => x.AppId == appId && x.HostName == hostName);
        }
        else if (!string.IsNullOrWhiteSpace(appId))
        {
            query = query.Where(x => x.AppId == appId);
        }

        // Groups violations by BlockedUri and Violated Directive and gets the latest stats.
        var violations = await (from violation in query
                                group violation by new
                                {
                                    violation.BlockedUri,
                                    violation.ViolatedDirective,
                                    violation.AppId,
                                    violation.HostName
                                } into violationGroup
                                select new
                                {
                                    Id = violationGroup.Select(x => x.Id).First(),
                                    Source = violationGroup.Key.BlockedUri,
                                    Directive = violationGroup.Key.ViolatedDirective,
                                    violationGroup.Key.AppId,
                                    violationGroup.Key.HostName,
                                    Violations = violationGroup.Sum(y => y.Instances),
                                    LastViolated = violationGroup.Max(y => y.LastReported)
                                }).ToListAsync();

        if (!string.IsNullOrWhiteSpace(source))
        {
            violations = violations.Where(x => x.Source is not null && x.Source.Contains(source, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(directive))
        {
            violations = violations.Where(x => x.Directive is not null && x.Directive.Equals(directive, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Convert to a model collection with a unique Id per row.
        return violations.Where(x => x.LastViolated >= threshold)
                         .Select(x => new ViolationReportSummary(x.Id, x.Source, x.Directive, x.AppId, x.HostName, x.Violations, x.LastViolated))
                         .OrderByDescending(x => x.LastViolated)
                         .ToList();
    }

    public async Task<int> DeleteAsync(DateTime threshold)
    {
        // Bind explicitly as datetime2 to match the column; an inferred SQL datetime has 1/300s precision
        // and would round an end-of-day threshold (23:59:59.9999999) up to midnight of the following day.
        var thresholdParameter = new SqlParameter("@threshold", SqlDbType.DateTime2) { Value = threshold };
        var itemsDeleted = await context.Value.ExecuteSqlAsync(DeleteSql, thresholdParameter);

        return itemsDeleted;
    }
}
namespace Stott.Security.Optimizely.Test.Features.Csp.Reporting;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using Moq;

using Newtonsoft.Json;

using NUnit.Framework;

using Stott.Security.Optimizely.Common;
using Stott.Security.Optimizely.Entities;
using Stott.Security.Optimizely.Features.Csp.AllowList;
using Stott.Security.Optimizely.Features.Csp.Reporting;
using Stott.Security.Optimizely.Features.Csp.Reporting.Models;
using Stott.Security.Optimizely.Features.Csp.Reporting.Service;
using Stott.Security.Optimizely.Features.Csp.Settings.Service;

[TestFixture]
public class CspReportingControllerTests
{
    private Mock<ICspViolationReportService> _mockReportService;

    private Mock<IAllowListService> _mockAllowListService;

    private Mock<ICspSettingsService> _mockSettingsService;

    private Mock<ILogger<CspReportingController>> _mockLogger;

    private Mock<HttpContext> _mockContext;

    private Mock<HttpRequest> _mockRequest;

    private HeaderDictionary _headers;

    private CspReportingController _controller;

    private static readonly Guid ReportSiteId = Guid.Parse("55555555-5555-5555-5555-555555555555");

    [SetUp]
    public void SetUp()
    {
        _mockReportService = new Mock<ICspViolationReportService>();

        _mockAllowListService = new Mock<IAllowListService>();

        _mockSettingsService = new Mock<ICspSettingsService>();
        _mockSettingsService.Setup(x => x.GetAsync(It.IsAny<Guid?>(), It.IsAny<string>()))
                            .ReturnsAsync(new CspSettings { IsEnabled = true, UseInternalReporting = true });

        _mockLogger = new Mock<ILogger<CspReportingController>>();

        _headers = new HeaderDictionary();

        _mockRequest = new Mock<HttpRequest>();
        _mockRequest.Setup(x => x.Headers).Returns(_headers);

        _mockContext = new Mock<HttpContext>();
        _mockContext.Setup(x => x.Request).Returns(_mockRequest.Object);

        _controller = new CspReportingController(
            _mockReportService.Object,
            _mockAllowListService.Object,
            _mockSettingsService.Object,
            _mockLogger.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = _mockContext.Object
            }
        };
    }

    [Test]
    [TestCase(false, false)]
    [TestCase(false, true)]
    [TestCase(true, false)]
    public async Task ReportToViolation_WhenReportingIsNotEnabled_ReturnsAnOkObjectResultWithoutSaving(bool isEnabled, bool useInternalReporting)
    {
        // Arrange
        _mockSettingsService.Setup(x => x.GetAsync(It.IsAny<Guid?>(), It.IsAny<string>()))
                            .ReturnsAsync(new CspSettings { IsEnabled = isEnabled, UseInternalReporting = useInternalReporting });

        // Act
        var result = await _controller.ReportToViolation();

        // Assert
        Assert.That(result, Is.AssignableTo<OkObjectResult>());

        _mockReportService.Verify(x => x.SaveAsync(It.IsAny<ICspReport>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never());
    }

    [Test]
    public void ReportToViolation_WhenTheCommandThrowsAnException_ThenTheErrorIsReThrown()
    {
        // Arrange
        var saveModel = new List<ReportToWrapper>
        {
            new() { CspReport = new ReportToBody() }
        };
        var saveModelJson = JsonConvert.SerializeObject(saveModel);
        var testStream = new MemoryStream(Encoding.UTF8.GetBytes(saveModelJson));

        _mockRequest.Setup(x => x.Body).Returns(testStream);

        _mockReportService.Setup(x => x.SaveAsync(It.IsAny<ICspReport>(), It.IsAny<Guid?>(), It.IsAny<string>()))
                          .ThrowsAsync(new Exception(string.Empty));
        
        _headers.Add("Content-Type", "application/reports+json");

        // Assert
        Assert.ThrowsAsync<Exception>(() => _controller.ReportToViolation());
    }

    [Test]
    public async Task ReportToViolation_WhenTheReportIsAnEmptyCollection_ThenNoAttemptToSaveOrCheckTheViolationIsMade()
    {
        // Arrange
        var saveModel = new List<ReportToWrapper>(0);
        var saveModelJson = JsonConvert.SerializeObject(saveModel);
        var testStream = new MemoryStream(Encoding.UTF8.GetBytes(saveModelJson));

        _mockRequest.Setup(x => x.Body).Returns(testStream);

        _headers.Add("Content-Type", "application/reports+json");

        // Act
        _ = await _controller.ReportToViolation();

        // Assert
        _mockReportService.Verify(x => x.SaveAsync(It.IsAny<ICspReport>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
        _mockAllowListService.Verify(x => x.IsOnAllowListAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never());
    }

    [Test]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public async Task ReportToViolation_WhenTheReportIsPopulatedCollection_ThenAnAttemptToSaveOrCheckTheViolationIsMadeForEveryReport(
        int numberOfReports)
    {
        // Arrange
        var saveModel = Enumerable.Range(1, numberOfReports)
                                  .Select(x => new ReportToWrapper
                                  {
                                      CspReport = new ReportToBody
                                      {
                                          BlockedUri = $"https://example.com/{x}/",
                                          EffectiveDirective = CspConstants.Directives.ScriptSource
                                      }
                                  })
                                  .ToList();
        var saveModelJson = JsonConvert.SerializeObject(saveModel);
        var testStream = new MemoryStream(Encoding.UTF8.GetBytes(saveModelJson));

        _mockRequest.Setup(x => x.Body).Returns(testStream);

        _headers.Add("Content-Type", "application/reports+json");

        // Act
        _ = await _controller.ReportToViolation();

        // Assert
        _mockReportService.Verify(x => x.SaveAsync(It.IsAny<ICspReport>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Exactly(numberOfReports));
        _mockAllowListService.Verify(x => x.IsOnAllowListAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Exactly(numberOfReports));
    }

    [Test]
    public async Task ReportToViolation_WhenTheCommandIsSuccessful_ThenAnOkResponseIsReturned()
    {
        // Arrange
        var saveModel = new List<ReportToWrapper>
        {
            new() { CspReport = new ReportToBody() }
        };
        var saveModelJson = JsonConvert.SerializeObject(saveModel);
        var testStream = new MemoryStream(Encoding.UTF8.GetBytes(saveModelJson));

        _mockRequest.Setup(x => x.Body).Returns(testStream);

        _headers.Add("Content-Type", "application/reports+json");

        // Act
        var response = await _controller.ReportToViolation();

        // Assert
        Assert.That(response, Is.AssignableFrom<OkResult>());
    }

    [Test]
    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public async Task ReportToViolation_AddsViolationToTheCspWhenItIsOnTheAllowList(bool isOnAllowList, int expectedUpdatesToCsp)
    {
        // Arrange
        var saveModel = new List<ReportToWrapper>
        {
            new() { CspReport = new ReportToBody() }
        };
        var saveModelJson = JsonConvert.SerializeObject(saveModel);
        var testStream = new MemoryStream(Encoding.UTF8.GetBytes(saveModelJson));

        _mockRequest.Setup(x => x.Body).Returns(testStream);

        _mockAllowListService.Setup(x => x.IsOnAllowListAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string>()))
                             .ReturnsAsync(isOnAllowList);

        _headers.Add("Content-Type", "application/reports+json");

        // Act
        await _controller.ReportToViolation();

        // Assert
        _mockAllowListService.Verify(x => x.AddFromAllowListToCspAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string>()), Times.Exactly(expectedUpdatesToCsp));
    }

    [Test]
    public void ReportSummary_WhenTheCommandThrowsAnException_ThenTheErrorIsReThrown()
    {
        // Arrange
        _mockReportService.Setup(x => x.GetReportAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<Guid?>(), It.IsAny<string>()))
                          .ThrowsAsync(new Exception(string.Empty));

        // Assert
        Assert.ThrowsAsync<Exception>(() => _controller.ReportSummary(string.Empty, string.Empty, null, null));
    }

    [Test]
    public async Task ReportSummary_WhenTheCommandIsSuccessful_ThenAnOkResponseIsReturned()
    {
        // Act
        var response = await _controller.ReportSummary(string.Empty, string.Empty, null, null);

        // Assert
        Assert.That(response, Is.AssignableFrom<ContentResult>());
        Assert.That((response as ContentResult).StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task ReportSummary_GivenConcreteSiteIdAndDirtyHost_ThenServiceIsCalledWithSanitizedHost()
    {
        // Act
        await _controller.ReportSummary(null, null, ReportSiteId, "https://example.com/");

        // Assert
        _mockReportService.Verify(x => x.GetReportAsync(null, null, It.IsAny<DateTime>(), ReportSiteId, "example.com"), Times.Once);
    }

    [Test]
    [TestCase("https://example.com/", "example.com")]
    [TestCase("example.com/", "example.com")]
    [TestCase("example.com", "example.com")]
    public async Task ReportSummary_GivenADirtyHostName_ThenTheHostIsSanitizedBeforeBeingPassedToTheService(string dirtyHost, string expected)
    {
        // Act
        await _controller.ReportSummary(null, null, ReportSiteId, dirtyHost);

        // Assert
        _mockReportService.Verify(x => x.GetReportAsync(null, null, It.IsAny<DateTime>(), ReportSiteId, expected), Times.Once);
    }

    [Test]
    [TestCase("2026-12-08T00:00:00")]
    [TestCase("2026-12-08T14:30:15")]
    [TestCase("2026-12-08T23:59:59")]
    public async Task DeleteReports_GivenABeforeDate_ThenDeletesReportsUpToTheEndOfThatDay(string beforeDate)
    {
        // Arrange
        var suppliedDate = DateTime.Parse(beforeDate, CultureInfo.InvariantCulture);
        var expectedThreshold = new DateTime(2026, 12, 9).AddTicks(-1);

        // Act
        _ = await _controller.DeleteReports(suppliedDate);

        // Assert
        _mockReportService.Verify(x => x.DeleteAsync(expectedThreshold), Times.Once);
    }

    [Test]
    public async Task DeleteReports_GivenNoBeforeDate_ThenDeletesReportsOlderThanTheRetentionPeriod()
    {
        // Arrange
        DateTime? capturedThreshold = null;
        _mockReportService.Setup(x => x.DeleteAsync(It.IsAny<DateTime>()))
                          .Callback<DateTime>(threshold => capturedThreshold = threshold)
                          .ReturnsAsync(0);

        // Act
        _ = await _controller.DeleteReports(null);

        // Assert
        Assert.That(capturedThreshold, Is.EqualTo(DateTime.Today.AddDays(0 - CspConstants.LogRetentionDays)));
    }

    [Test]
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(25)]
    public async Task DeleteReports_WhenSuccessful_ThenReturnsAnOkJsonResponseWithTheDeletedCount(int deletedCount)
    {
        // Arrange
        _mockReportService.Setup(x => x.DeleteAsync(It.IsAny<DateTime>()))
                          .ReturnsAsync(deletedCount);

        // Act
        var response = await _controller.DeleteReports(new DateTime(2026, 12, 8));

        // Assert
        Assert.That(response, Is.AssignableFrom<ContentResult>());

        var contentResult = (ContentResult)response;
        Assert.That(contentResult.StatusCode, Is.EqualTo(200));

        using var json = System.Text.Json.JsonDocument.Parse(contentResult.Content);
        Assert.That(json.RootElement.GetProperty("deletedCount").GetInt32(), Is.EqualTo(deletedCount));
    }

    [Test]
    public async Task DeleteReports_GivenAnInvalidBeforeDate_ThenReturnsABadRequestWithoutDeletingAnyReports()
    {
        // Arrange: model binding of a value such as "not-a-date" leaves beforeDate null and records a model state error.
        _controller.ModelState.AddModelError("beforeDate", "The value 'not-a-date' is not valid.");

        // Act
        var response = await _controller.DeleteReports(null);

        // Assert
        Assert.That(response, Is.AssignableFrom<BadRequestObjectResult>());
        _mockReportService.Verify(x => x.DeleteAsync(It.IsAny<DateTime>()), Times.Never);
    }

    [Test]
    public void DeleteReports_WhenTheServiceThrowsAnException_ThenTheErrorIsReThrown()
    {
        // Arrange
        _mockReportService.Setup(x => x.DeleteAsync(It.IsAny<DateTime>()))
                          .ThrowsAsync(new Exception(string.Empty));

        // Assert
        Assert.ThrowsAsync<Exception>(() => _controller.DeleteReports(new DateTime(2026, 12, 8)));
    }
}
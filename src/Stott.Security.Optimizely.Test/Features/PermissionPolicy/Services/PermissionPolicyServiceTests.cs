using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Moq;

using NUnit.Framework;

using Stott.Security.Optimizely.Features.Caching;
using Stott.Security.Optimizely.Features.Header;
using Stott.Security.Optimizely.Features.PermissionPolicy;
using Stott.Security.Optimizely.Features.PermissionPolicy.Models;
using Stott.Security.Optimizely.Features.PermissionPolicy.Repository;
using Stott.Security.Optimizely.Features.PermissionPolicy.Service;
using Stott.Security.Optimizely.Test.TestCases;

namespace Stott.Security.Optimizely.Test.Features.PermissionPolicy.Services;

public sealed class PermissionPolicyServiceTests
{
    private Mock<ICacheWrapper> _mockCache;

    private Mock<IPermissionPolicyRepository> _mockRepository;

    private PermissionPolicyService _service;

    private static readonly Guid SiteAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    [SetUp]
    public void SetUp()
    {
        _mockCache = new Mock<ICacheWrapper>();
        _mockRepository = new Mock<IPermissionPolicyRepository>();
        _service = new PermissionPolicyService(_mockCache.Object, _mockRepository.Object);
    }

    [Test]
    public async Task GetPermissionPolicySettingsAsync_WhenSettingsAreInTheCache_ThenDataIsNotRetrievedFromTheRepository()
    {
        // Arrange
        var settings = new PermissionPolicySettingsModel();
        _mockCache.Setup(x => x.Get<PermissionPolicySettingsModel>(It.IsAny<string>())).Returns(settings);

        // Act
        var result = await _service.GetPermissionPolicySettingsAsync(null, null);

        // Assert
        Assert.That(result, Is.EqualTo(settings));
        _mockRepository.Verify(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task GetPermissionPolicySettingsAsync_WhenSettingsAreNotInTheCache_ThenDataIsRetrievedFromTheRepository()
    {
        // Arrange
        var settings = new PermissionPolicySettingsModel();
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(settings);

        // Act
        var result = await _service.GetPermissionPolicySettingsAsync(null, null);

        // Assert
        Assert.That(result, Is.EqualTo(settings));
        _mockRepository.Verify(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
        _mockCache.Verify(x => x.Add(It.IsAny<string>(), settings), Times.Once);
    }

    [Test]
    public async Task ListDirectivesAsync_WhenDirectivesAreInTheCache_ThenDataIsNotRetrievedFromTheRepository()
    {
        // Arrange
        var directives = new List<PermissionPolicyDirectiveModel>();
        _mockCache.Setup(x => x.Get<List<PermissionPolicyDirectiveModel>>(It.IsAny<string>())).Returns(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        Assert.That(result, Is.EqualTo(directives));
        _mockRepository.Verify(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task ListDirectivesAsync_WhenDirectivesAreNotInTheCache_ThenDataIsRetrievedFromTheRepository()
    {
        // Arrange
        var directives = new List<PermissionPolicyDirectiveModel>();
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        Assert.That(result, Is.EqualTo(directives));
        _mockRepository.Verify(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
        _mockCache.Verify(x => x.Add(It.IsAny<string>(), directives), Times.Once);
    }

    [Test]
    public async Task ListDirectivesAsync_WhenTheRepositoryReturnsNoDirectives_ThenDefaultDirectivesAreAdded()
    {
        // Arrange
        var directives = new List<PermissionPolicyDirectiveModel>();
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        Assert.That(result, Has.Count.EqualTo(PermissionPolicyConstants.DefaultDirectives.Count));
        foreach (var directive in PermissionPolicyConstants.DefaultDirectives)
        {
            Assert.That(result, Has.Some.Matches<PermissionPolicyDirectiveModel>(x => x.Name == directive));
        }
    }

    [Test]
    public async Task ListDirectivesAsync_WhenTheRepositoryReturnsSomeDirectives_ThenDefaultDirectivesAreAdded()
    {
        // Arrange
        var random = new Random();
        var policyOneIndex = random.Next(0, PermissionPolicyConstants.DefaultDirectives.Count - 1);
        var policyTwoIndex = random.Next(0, PermissionPolicyConstants.DefaultDirectives.Count - 1);
        while (policyOneIndex == policyTwoIndex)
        {
            policyTwoIndex = random.Next(0, PermissionPolicyConstants.DefaultDirectives.Count - 1);
        }

        var directives = new List<PermissionPolicyDirectiveModel>
        {
            new() {
                Name = PermissionPolicyConstants.DefaultDirectives[policyOneIndex],
                EnabledState = PermissionPolicyEnabledState.All,
                Sources = []
            },
            new() {
                Name = PermissionPolicyConstants.DefaultDirectives[policyTwoIndex],
                EnabledState = PermissionPolicyEnabledState.Disabled,
                Sources = []
            }
        };
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        Assert.That(result, Has.Count.EqualTo(PermissionPolicyConstants.DefaultDirectives.Count));
        foreach (var directive in PermissionPolicyConstants.DefaultDirectives)
        {
            Assert.That(result, Has.Some.Matches<PermissionPolicyDirectiveModel>(x => x.Name == directive));
        }
    }

    [Test]
    public async Task ListDirectivesAsync_WhenADeprecatedDirectiveHasNotBeenConfigured_ThenItIsNotReturned()
    {
        // Arrange
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new List<PermissionPolicyDirectiveModel>());

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        Assert.That(result, Has.None.Matches<PermissionPolicyDirectiveModel>(x => x.Name == PermissionPolicyConstants.DocumentDomain));
    }

    [Test]
    public async Task ListDirectivesAsync_WhenADeprecatedDirectiveHasBeenConfigured_ThenItIsReturnedAndFlaggedAsDeprecated()
    {
        // Arrange
        var entity = new Stott.Security.Optimizely.Entities.PermissionPolicy
        {
            Directive = PermissionPolicyConstants.DocumentDomain,
            EnabledState = nameof(PermissionPolicyEnabledState.None)
        };
        var directives = new List<PermissionPolicyDirectiveModel>
        {
            new(entity, PermissionPolicyConstants.Find(PermissionPolicyConstants.DocumentDomain))
        };
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, null, PermissionPolicyEnabledFilter.All);

        // Assert
        var deprecatedDirective = result.FirstOrDefault(x => x.Name == PermissionPolicyConstants.DocumentDomain);
        Assert.That(deprecatedDirective, Is.Not.Null);
        Assert.That(deprecatedDirective!.IsDeprecated, Is.True);
    }

    [Test]
    [TestCaseSource(typeof(PermissionPolicyServiceTestCases), nameof(PermissionPolicyServiceTestCases.FilterDirectiveTests))]
    public async Task ListDirectivesAsync_FiltersDirectivesAppropriately(string sourceFilter, PermissionPolicyEnabledFilter enabledFilter, string expectedDirectives)
    {
        // Arrange
        var directives = new List<PermissionPolicyDirectiveModel>
        {
            new() { Name = PermissionPolicyConstants.Accelerometer, EnabledState = PermissionPolicyEnabledState.Disabled, Sources = [] },
            new() { Name = PermissionPolicyConstants.AmbientLightSensor, EnabledState = PermissionPolicyEnabledState.None, Sources = [] },
            new() { Name = PermissionPolicyConstants.AttributionReporting, EnabledState = PermissionPolicyEnabledState.All, Sources = [] },
            new() { Name = PermissionPolicyConstants.Autoplay, EnabledState = PermissionPolicyEnabledState.ThisSite, Sources = [] },
            new() { Name = PermissionPolicyConstants.Bluetooth, EnabledState = PermissionPolicyEnabledState.SpecificSites, Sources = [new PermissionPolicyUrl { Url = "https://www.exampleone.com" }] },
            new() { Name = PermissionPolicyConstants.BrowsingTopics, EnabledState = PermissionPolicyEnabledState.ThisAndSpecificSites, Sources = [new PermissionPolicyUrl { Url = "https://www.exampletwo.com" }] },
        };
        _mockRepository.Setup(x => x.ListDirectivesAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(directives);

        // Act
        var result = await _service.ListDirectivesAsync(null, null, sourceFilter, enabledFilter);
        var filteredDirectives = string.Join(",", result.Select(x => x.Name));

        // Assert
        Assert.That(filteredDirectives, Is.EqualTo(expectedDirectives));
    }

    [Test]
    public void SaveDirectiveAsync_WhenModelIsNull_ThenAnExceptionIsThrown()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await _service.SaveDirectiveAsync(null, "Test", null, null));
    }

    [Test]
    [TestCaseSource(typeof(CommonTestCases), nameof(CommonTestCases.EmptyNullOrWhitespaceStrings))]
    public void SaveDirectiveAsync_WhenModifiedByIsNullOrWhitespace_ThenAnExceptionIsThrown(string modifiedBy)
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await _service.SaveDirectiveAsync(new SavePermissionPolicyModel(), modifiedBy, null, null));
    }

    [Test]
    public async Task SaveDirectiveAsync_WhenModelAndModifiedByIsValid_ThenDataIsSavedToTheRepository()
    {
        // Arrange
        var model = new SavePermissionPolicyModel
        {
            Name = "Test",
            EnabledState = PermissionPolicyEnabledState.All,
            Sources = []
        };

        // Act
        await _service.SaveDirectiveAsync(model, "Test", null, null);

        // Assert
        _mockRepository.Verify(x => x.SaveDirectiveAsync(model, "Test", It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void SaveSettingsAsync_WhenModelIsNull_ThenAnExceptionIsThrown()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await _service.SaveSettingsAsync(null, "Test", null, null));
    }

    [Test]
    [TestCaseSource(typeof(CommonTestCases), nameof(CommonTestCases.EmptyNullOrWhitespaceStrings))]
    public void SaveSettingsAsync_WhenModifiedByIsNullOrWhitespace_ThenAnExceptionIsThrown(string modifiedBy)
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await _service.SaveSettingsAsync(new PermissionPolicySettingsModel(), modifiedBy, null, null));
    }

    [Test]
    public async Task SaveSettingsAsync_WhenModelAndModifiedByIsValid_ThenDataIsSavedToTheRepository()
    {
        // Arrange
        var model = new PermissionPolicySettingsModel
        {
            IsEnabled = true
        };

        // Act
        await _service.SaveSettingsAsync(model, "Test", null, null);

        // Assert
        _mockRepository.Verify(x => x.SaveSettingsAsync(model, "Test", It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheHasCompiledHeaders_ThenHeadersAreReturnedFromCacheAndNotTheRepository()
    {
        // Arrange
        _mockCache.Setup(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>())).Returns(new CompiledPermissionPolicy { IsEnabled = true, Directives = ["Test"] });

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        _mockCache.Verify(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>()), Times.Once);
        _mockRepository.Verify(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreDisabled_ThenOnlyTheSettingsAreRetrievedAndCached()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = false });

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        _mockCache.Verify(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>()), Times.Once);
        _mockCache.Verify(x => x.Add(It.IsAny<string>(), It.IsAny<CompiledPermissionPolicy>()), Times.Once);
        _mockRepository.Verify(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
        _mockRepository.Verify(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreEnabled_ThenSettingsAndDirectivesAreRetrievedAndCached()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = true });
        _mockRepository.Setup(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(["Test"]);

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        _mockCache.Verify(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>()), Times.Once);
        _mockCache.Verify(x => x.Add(It.IsAny<string>(), It.IsAny<CompiledPermissionPolicy>()), Times.Once);
        _mockRepository.Verify(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
        _mockRepository.Verify(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCachedDataIsDisabled_ThenNoHeadersAreReturned()
    {
        // Arrange
        _mockCache.Setup(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>())).Returns(new CompiledPermissionPolicy { IsEnabled = false });

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCachedDataIsEnabledButThereAreNoDirectives_ThenNoHeadersAreReturned()
    {
        // Arrange
        _mockCache.Setup(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>())).Returns(new CompiledPermissionPolicy { IsEnabled = true, Directives = []});

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCachedDataIsEnabled_ThenHeadersAreReturned()
    {
        // Arrange
        _mockCache.Setup(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>())).Returns(new CompiledPermissionPolicy { IsEnabled = true, Directives = ["Test"] });

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result, Has.Some.Matches<HeaderDto>(x => x.Key == PermissionPolicyConstants.PermissionPolicyHeader && x.Value == "Test"));
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCachedDataIsEnabledAndTwoDirectivesExist_ThenHeadersAreReturned()
    {
        // Arrange
        var cachedData = new CompiledPermissionPolicy { IsEnabled = true, Directives = ["Test", "Example"] };
        _mockCache.Setup(x => x.Get<CompiledPermissionPolicy>(It.IsAny<string>())).Returns(cachedData);

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result, Has.Some.Matches<HeaderDto>(x => x.Key == PermissionPolicyConstants.PermissionPolicyHeader && x.Value == "Test, Example"));
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreDisabled_ThenNoHeadersAreReturned()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = false });

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreEnabledButThereAreNoDirectives_ThenNoHeadersAreReturned()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = true });
        _mockRepository.Setup(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync([]);

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreEnabledAndThereIsOneDirective_ThenHeadersAreReturned()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = true });
        _mockRepository.Setup(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(["Test"]);

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result, Has.Some.Matches<HeaderDto>(x => x.Key == PermissionPolicyConstants.PermissionPolicyHeader && x.Value == "Test"));
    }

    [Test]
    public async Task GetCompiledHeaders_GivenCacheIsEmptyAndSettingsAreEnabledAndThereAreTwoDirectives_ThenHeadersAreReturned()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetSettingsAsync(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(new PermissionPolicySettingsModel { IsEnabled = true });
        _mockRepository.Setup(x => x.ListDirectiveFragments(It.IsAny<Guid?>(), It.IsAny<string>())).ReturnsAsync(["Test", "Example"]);

        // Act
        var result = await _service.GetCompiledHeaders(null, null);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result, Has.Some.Matches<HeaderDto>(x => x.Key == PermissionPolicyConstants.PermissionPolicyHeader && x.Value == "Test, Example"));
    }

    [Test]
    public async Task ExistsForContextAsync_GivenGlobalScope_ReturnsExpectedSentinel()
    {
        // The permission policy service returns true for the Global scope (it always exists).
        // Act
        var result = await _service.ExistsForContextAsync(null, null);

        // Assert
        Assert.That(result, Is.True);
        _mockRepository.Verify(x => x.GetSettingsByContextAsync(It.IsAny<Guid?>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task CreateOverrideAsync_GivenHostLevelTarget_CopiesFromSiteLevel()
    {
        // Act
        await _service.CreateOverrideAsync(SiteAId, "host.com", "user");

        // Assert
        _mockRepository.Verify(x => x.CreateOverrideAsync(SiteAId, null, SiteAId, "host.com", "user"), Times.Once);
    }

    [Test]
    public async Task CreateOverrideAsync_GivenSiteLevelTarget_CopiesFromGlobal()
    {
        // Act
        await _service.CreateOverrideAsync(SiteAId, null, "user");

        // Assert
        _mockRepository.Verify(x => x.CreateOverrideAsync(null, null, SiteAId, null, "user"), Times.Once);
    }
}
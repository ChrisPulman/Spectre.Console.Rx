// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests how CI environment markers affect terminal capabilities.</summary>
public sealed class ProfileEnrichmentTests
{
    /// <summary>Named custom enrichers are applied, while an empty name is rejected.</summary>
    /// <returns>A task that completes after checking the custom enricher contract.</returns>
    [Test]
    public async Task Create_CustomEnrichers_ValidateNamesAndApplyChanges()
    {
        const string name = "Custom terminal";
        var enrichment = new ProfileEnrichment { UseDefaultEnrichers = false, Enrichers = [new CustomEnricher(name)] };
        var settings = new AnsiConsoleSettings { Ansi = AnsiSupport.No, Enrichment = enrichment };

        var profile = AnsiConsole.Create(settings).Profile;

        await Assert.That(profile.Enrichers).Contains(name);
        await Assert.That(profile.Capabilities.Ansi).IsTrue();

        enrichment.Enrichers = [new CustomEnricher(string.Empty)];
        await Assert.That(() => AnsiConsole.Create(settings)).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>A recognized environment marker registers the CI provider and disables interactive prompts.</summary>
    /// <param name="key">The CI environment variable name.</param>
    /// <param name="value">The CI environment variable value.</param>
    /// <param name="expectedName">The expected provider name.</param>
    /// <param name="forceAnsi">Whether the provider enables ANSI.</param>
    /// <returns>A task that completes after checking the enriched profile.</returns>
    [Test]
    [Arguments("appveyor", "true", "AppVeyor", false)]
    [Arguments("TF_BUILD", "true", "AzurePipeline", true)]
    [Arguments("bamboo_buildNumber", "value", "Bamboo", false)]
    [Arguments("BITBUCKET_REPO_OWNER", "value", "Bitbucket", false)]
    [Arguments("BITRISE_BUILD_URL", "value", "Bitrise", false)]
    [Arguments("ContinuaCI.Version", "value", "ContinuaCI", false)]
    [Arguments("GITHUB_ACTIONS", "true", "GitHub", true)]
    [Arguments("CI_SERVER", "yes", "GitLab", false)]
    [Arguments("GO_SERVER_URL", "value", "GoCD", false)]
    [Arguments("JENKINS_URL", "value", "Jenkins", false)]
    [Arguments("BuildRunner", "myget", "MyGet", false)]
    [Arguments("TEAMCITY_VERSION", "value", "TeamCity", false)]
    [Arguments("TF_BUILD", "true", "TFS", true)]
    [Arguments("TRAVIS", "true", "Travis", false)]
    public async Task Create_DefaultEnrichers_ApplyCiCapabilities(string key, string value, string expectedName, bool forceAnsi)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            Interactive = InteractionSupport.Yes,
            EnvironmentVariables = new Dictionary<string, string> { [key] = value },
        });

        await Assert.That(console.Profile.Enrichers).Contains(expectedName);
        await Assert.That(console.Profile.Capabilities.Interactive).IsFalse();
        await Assert.That(console.Profile.Capabilities.Ansi).IsEqualTo(forceAnsi);
    }

    /// <summary>CI markers are ignored when default enrichers are disabled.</summary>
    /// <returns>A task that completes after checking the default capability state.</returns>
    [Test]
    public async Task Create_DisabledDefaultEnrichers_PreservesInteractionSetting()
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Interactive = InteractionSupport.Yes,
            EnvironmentVariables = new Dictionary<string, string> { ["APPVEYOR"] = "true" },
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
        });

        await Assert.That(console.Profile.Enrichers.Count).IsEqualTo(1);
        await Assert.That(console.Profile.Enrichers).Contains("Default");
        await Assert.That(console.Profile.Capabilities.Interactive).IsTrue();
    }

    /// <summary>Enables ANSI as an observable profile enrichment.</summary>
    /// <param name="name">The name registered with the profile.</param>
    private sealed class CustomEnricher(string name) : IProfileEnricher
    {
        /// <inheritdoc/>
        public string Name => name;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Enabled(IDictionary<string, string> environmentVariables) => true;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Enrich(Profile profile) => profile.Capabilities.Ansi = true;
    }
}

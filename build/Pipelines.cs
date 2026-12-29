using System;
using System.Collections.Generic;
using System.Linq;
using Candoumbe.Pipelines.Components;
using Candoumbe.Pipelines.Components.GitHub;
using Candoumbe.Pipelines.Components.NuGet;
using Candoumbe.Pipelines.Tools;
using Fallout.Common;
using Fallout.Common.CI.GitHubActions;
using Fallout.Common.IO;
using Fallout.Common.ProjectModel;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Codecov;
using Fallout.Common.Tools.DotNet;
using Fallout.Common.Tools.GitHub;
using Fallout.Solutions;
using static Fallout.Common.Tools.DotNet.DotNetTasks;

[GitHubActions("integration", GitHubActionsImage.Ubuntu2204,
    AutoGenerate = false,
    FetchDepth = 0,
    InvokedTargets =
    [
        nameof(ICompile.Compile),
        nameof(IUnitTest.UnitTests),
        nameof(IPushNugetPackages.Pack),
        nameof(IPushNugetPackages.Publish)
    ],
    CacheKeyFiles =
    [
        "src/**/*.csproj",
        "test/**/*.csproj",
        "test/**/*/stryker-config.json",
        "test/**/*/xunit.runner.json"
    ],
    OnPushBranchesIgnore = [IGitFlowWithPullRequest.MainBranchName],
    EnableGitHubToken = true,
    ImportSecrets =
    [
        nameof(IPushNugetPackages.NuGetApiKey),
        nameof(IReportCoverage.CodecovToken)
    ],
    PublishArtifacts = true,
    OnPullRequestExcludePaths =
    [
        "docs/*",
        "README.md",
        "CHANGELOG.md",
        "LICENSE"
    ]
)]
[GitHubActions("nightly", GitHubActionsImage.Ubuntu2204,
    AutoGenerate = false,
    FetchDepth = 0,
    OnCronSchedule = "0 0 * * *",
    OnPushBranches = [IGitFlow.DevelopBranchName],
    OnPushExcludePaths =
    [
        "docs/*",
        "README.md",
        "CHANGELOG.md",
        "LICENSE"
    ],
    InvokedTargets = [
        nameof(IMutationTest.MutationTests),
        nameof(IPushNugetPackages.Pack)
    ],
    CacheKeyFiles =
    [
        "src/**/*.csproj",
        "test/**/*.csproj",
        "test/**/*/stryker-config.json",
        "test/**/*/xunit.runner.json"
    ],
    EnableGitHubToken = true,
    ImportSecrets =
    [
        nameof(IPushNugetPackages.NuGetApiKey),
        nameof(IReportCoverage.CodecovToken),
        nameof(IMutationTest.StrykerDashboardApiKey)
    ],
    PublishArtifacts = true
)]
[GitHubActions("nightly-manual", GitHubActionsImage.Ubuntu2204,
    AutoGenerate = false,
    FetchDepth = 0,
    On = [GitHubActionsTrigger.WorkflowDispatch],
    InvokedTargets = [
        nameof(IMutationTest.MutationTests),
        nameof(IPushNugetPackages.Pack)
    ],
    CacheKeyFiles =
    [
        "src/**/*.csproj",
        "test/**/*.csproj",
        "test/**/*/stryker-config.json",
        "test/**/*/xunit.runner.json"
    ],
    EnableGitHubToken = true,
    ImportSecrets =
    [
        nameof(IPushNugetPackages.NuGetApiKey),
        nameof(IReportCoverage.CodecovToken),
        nameof(IMutationTest.StrykerDashboardApiKey)
    ],
    PublishArtifacts = true
)]

[GitHubActions("delivery", GitHubActionsImage.Ubuntu2204,
    AutoGenerate = false,
    FetchDepth = 0,
    InvokedTargets = [nameof(IPushNugetPackages.Pack), nameof(IPushNugetPackages.Publish), nameof(ICreateGithubRelease.AddGithubRelease)],
    CacheKeyFiles =
    [
        "src/**/*.csproj",
        "test/**/*.csproj",
        "test/**/*/stryker-config.json",
        "test/**/*/xunit.runner.json"
    ],
    OnPushBranches = [IGitFlowWithPullRequest.MainBranchName],
    EnableGitHubToken = true,
    ImportSecrets =
    [
        nameof(IPushNugetPackages.NuGetApiKey),
        nameof(IReportCoverage.CodecovToken)
    ],
    PublishArtifacts = true,
    OnPullRequestExcludePaths =
    [
        "docs/*",
        "README.md",
        "CHANGELOG.md",
        "LICENSE"
    ]
)]
[GitHubActions("perf-manual", GitHubActionsImage.Ubuntu2204,
    AutoGenerate = false,
    FetchDepth = 0,
    InvokedTargets = [nameof(IBenchmark.Benchmarks)],
    CacheKeyFiles =
    [
        "src/**/*.csproj",
        "test/**/*.csproj",
        "test/**/*/stryker-config.json",
        "test/**/*/xunit.runner.json"
    ],
    On = [GitHubActionsTrigger.WorkflowDispatch],
    EnableGitHubToken = true,
    PublishArtifacts = true
)]
public class Pipelines : EnhancedBuild,
    IHaveSolution,
    IHaveSourceDirectory,
    IHaveTestDirectory,
    IHaveChangeLog,
    IClean,
    IRestore,
    ICompile,
    IUnitTest,
    IBenchmark,
    IHaveGitVersion,
    IMutationTest,
    IReportUnitTestCoverage,
    IPack,
    IPushNugetPackages,
    ICreateGithubRelease,
    IGitFlowWithPullRequest,
    ICanRegenerateGitHubWorkflows
{
    [Required]
    [Fallout.Solutions.Solution]
    public Fallout.Common.ProjectModel.Solution Solution;

    ///<inheritdoc/>
    Fallout.Common.ProjectModel.Solution IHaveSolution.Solution => Solution;

    public static int Main() => Execute<Pipelines>(x => ((ICompile)x).Compile);

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IClean.DirectoriesToDelete =>
    [
        .. this.Get<IHaveSourceDirectory>().SourceDirectory.GlobDirectories("**/obj", "**/bin"),
        .. this.Get<IHaveTestDirectory>().TestDirectory.GlobDirectories("**/obj", "**/bin")
    ];

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IClean.DirectoriesToEnsureExistence =>
    [
        this.Get<IHaveArtifacts>().OutputDirectory,
        this.Get<IHaveArtifacts>().ArtifactsDirectory
    ];

    ///<inheritdoc/>
    IEnumerable<Project> IUnitTest.UnitTestsProjects => this.Get<IHaveSolution>().Solution.GetAllProjects("*.UnitTests");

    ///<inheritdoc/>
    Configure<DotNetTestSettings, (Project project, string framework)> IUnitTest.ProjectUnitTestSettings => (settings, unitTestRunContext) => settings
        .ResetProjectFile()
        //.ClearLoggers()
        .SetProcessAdditionalArguments($"--project {unitTestRunContext.project.Path}");


    /// <summary>
    /// Architectural test projects
    /// </summary>
    public IEnumerable<Project> ArchitecturalTestsProjects => this.Get<IHaveSolution>().Solution.GetAllProjects("*.ArchitecturalTests");

    public Target ArchitecturalTests => _ => _.TryTriggeredBy<IUnitTest>()
                                            .TryBefore<IMutationTest>(target => target.MutationTests)
                                            .Description("Runs architectural tests")
                                            .Executes(() =>

                                                          DotNetTest(s => s.SetConfiguration(Configuration.Debug)
                                                                         .CombineWith(ArchitecturalTestsProjects,
                                                                                      (setting, project) => setting.SetProjectFile(project)
                                                                                          .CombineWith(project.GetTargetFrameworks(),
                                                                                                       (x, framework) => x.SetFramework(framework)))
                                                                    )
                                                     );

    ///<inheritdoc/>
    IEnumerable<MutationProjectConfiguration> IMutationTest.MutationTestsProjects =>
    [
        .. s_projects.Select(projectName => new MutationProjectConfiguration(Solution.AllProjects.Single(project => string.Equals(project.Name, projectName, StringComparison.InvariantCultureIgnoreCase)),
                                         this.Get<IHaveSolution>().Solution.GetAllProjects("*.UnitTests"),
                                         (this.Get<IHaveTestDirectory>().TestDirectory / $"{projectName}.UnitTests" / "stryker-config.json") switch
                                         {
                                             var configFilePath when configFilePath.FileExists() => configFilePath,
                                             _ => null
                                         }))
            .Where(mutationTest => mutationTest.ConfigurationFile is not null)
    ];

    ///<inheritdoc/>
    IEnumerable<AbsolutePath> IPack.PackableProjects => this.Get<IHaveSourceDirectory>().SourceDirectory.GlobFiles("**/*.csproj");

    ///<inheritdoc/>
    IEnumerable<PushNugetPackageConfiguration> IPushNugetPackages.PublishConfigurations =>
    [
        new NugetPushConfiguration(
            apiKey: this.Get<IPushNugetPackages>()?.NuGetApiKey,
            source: new Uri("https://api.nuget.org/v3/index.json"),
            canBeUsed: () => this.Get<IPushNugetPackages>()?.NuGetApiKey is not null
        ),
        new GitHubPushNugetConfiguration(
            githubToken: this.Get<ICreateGithubRelease>()?.GitHubToken,
            source: new Uri($"https://nuget.pkg.github.com/{this.Get<IHaveGitHubRepository>().GitRepository.GetGitHubOwner()}/index.json"),
            canBeUsed: () => this is ICreateGithubRelease { GitHubToken: not null } )
    ];

    public Target Tests => _ => _
        .TryDependsOn<IUnitTest>(x => x.UnitTests)
        //.TryDependsOn<IMutationTest>(x => x.MutationTests)
        .Description("Run both unit and mutation tests");

    ///<inheritdoc/>
    bool IReportCoverage.ReportToCodeCov => this.Get<IReportCoverage>().CodecovToken is not null;

    ///<inheritdoc/>
    Configure<CodecovSettings> IReportUnitTestCoverage.CodecovSettings => _ => _.SetFramework("netcoreapp3.1");

    // /// <inheritdoc />
    // Configure<StrykerSettings> IMutationTest.StrykerArgumentsSettings => options => options
    //                                                                          .When(_ => IsLocalBuild, settings => settings.SetReporters(StrykerReporter.Html));

    protected override void OnBuildCreated()
    {
        if (IsServerBuild)
        {
            Environment.SetEnvironmentVariable("DOTNET_ROLL_FORWARD", "LatestMajor");
        }
    }

    ///<inheritdoc/>
    IEnumerable<Project> IBenchmark.BenchmarkProjects => this.Get<IHaveSolution>().Solution.GetAllProjects("*.PerformanceTests");

    private static readonly string[] s_projects = [
        "Candoumbe.Types.Core",
        "Candoumbe.Types.Strings",
        "Candoumbe.Types.Calendar",
        "Candoumbe.Types.Numerics"
    ];
}
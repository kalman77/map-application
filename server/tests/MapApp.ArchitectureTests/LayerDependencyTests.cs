using System.Reflection;
using MapApp.Api.Controllers;
using NetArchTest.Rules;

namespace MapApp.ArchitectureTests;

/// <summary>Enforces the Clean Architecture dependency rule: source dependencies point inward only.</summary>
public class LayerDependencyTests
{
    private static readonly Assembly Domain = typeof(Domain.Entities.Polygon).Assembly;
    private static readonly Assembly Application = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly Api = typeof(PolygonsController).Assembly;

    [Fact]
    public void Domain_depends_on_nothing_else()
    {
        AssertNoDependency(Domain, "MapApp.Application", "MapApp.Infrastructure", "MapApp.Api", "MongoDB", "Microsoft.AspNetCore", "FluentValidation");
    }

    [Fact]
    public void Application_does_not_depend_on_outer_layers_or_frameworks()
    {
        AssertNoDependency(Application, "MapApp.Infrastructure", "MapApp.Api", "MongoDB", "Microsoft.AspNetCore");
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_the_web_layer()
    {
        AssertNoDependency(Infrastructure, "MapApp.Api", "Microsoft.AspNetCore");
    }

    [Fact]
    public void Controllers_do_not_use_MongoDB_or_repositories()
    {
        var result = Types.InAssembly(Api)
            .That().ResideInNamespace("MapApp.Api.Controllers")
            .ShouldNot().HaveDependencyOnAny("MongoDB", "MapApp.Infrastructure", "MapApp.Application.Abstractions")
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static void AssertNoDependency(Assembly assembly, params string[] forbidden)
    {
        var result = Types.InAssembly(assembly).ShouldNot().HaveDependencyOnAny(forbidden).GetResult();
        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string Describe(TestResult result) =>
        "Offending types: " + string.Join(", ", result.FailingTypeNames ?? []);
}

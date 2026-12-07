using System.Reflection;
using Microsoft.AspNetCore.Mvc;

namespace SmartMess.Tests.Architecture;

/// <summary>Keeps the layers apart: WebAPI > Configuration > Application > Infrastructure, Persistence > Shared > Domain.</summary>
public class LayerTests
{
    [Theory]
    [InlineData("Domain", "Shared,Persistence,Infrastructure,Application,Configuration,WebAPI")]
    [InlineData("Shared", "Persistence,Infrastructure,Application,Configuration,WebAPI")]
    [InlineData("Persistence", "Infrastructure,Application,Configuration,WebAPI")]
    [InlineData("Infrastructure", "Persistence,Application,Configuration,WebAPI")]
    [InlineData("Application", "Configuration,WebAPI")]
    public void Lower_layers_do_not_know_higher_ones(string layer, string forbidden)
    {
        var used = Assembly.Load($"SmartMess.{layer}").GetReferencedAssemblies().Select(a => a.Name).ToList();
        Assert.DoesNotContain(used, name => forbidden.Split(',').Any(f => name == $"SmartMess.{f}"));
    }

    [Fact]
    public void Controllers_use_services_and_never_the_database()
    {
        var parameters = typeof(Program).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase))).SelectMany(t => t.GetConstructors()).SelectMany(c => c.GetParameters());
        Assert.DoesNotContain(parameters, p => p.ParameterType.Namespace!.StartsWith("SmartMess.Persistence"));
    }

    [Fact]
    public void Services_reach_data_only_through_the_unit_of_work()
    {
        var parameters = typeof(MessContext).Assembly.GetTypes().SelectMany(t => t.GetConstructors()).SelectMany(c => c.GetParameters());
        Assert.DoesNotContain(parameters, p => p.ParameterType == typeof(SmartMessDbContext));
    }
}

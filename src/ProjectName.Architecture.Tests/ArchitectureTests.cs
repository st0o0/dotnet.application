using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Arch = ArchUnitNET.Domain.Architecture;

namespace ProjectName.Architecture.Tests;

public sealed class ArchitectureTests
{
    private static readonly Arch _architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(AssemblyMarker).Assembly,
            typeof(Core.AssemblyMarker).Assembly,
            typeof(Messages.AssemblyMarker).Assembly)
        .Build();

    [Fact]
    public void Messages_Should_Not_Reference_Core()
    {
        var messagesTypes = Types().That().ResideInAssembly(typeof(Messages.AssemblyMarker).Assembly);
        var coreTypes = Types().That().ResideInAssembly(typeof(Core.AssemblyMarker).Assembly);

        var rule = messagesTypes.Should().NotDependOnAny(coreTypes);
        rule.Check(_architecture);
    }
}

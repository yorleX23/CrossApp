using System.Reflection;
using Core.Domain;

namespace Core.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void CoreShouldNotReferenceInfrastructureOrWebAssemblies()
    {
        Assembly coreAssembly = typeof(Product).Assembly;
        AssemblyName[] referencedAssemblies = coreAssembly.GetReferencedAssemblies();

        Assert.DoesNotContain(referencedAssemblies, a =>
            a.Name is not null &&
            (a.Name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase) ||
             a.Name.StartsWith("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase) ||
             a.Name.Equals("Infrastructure", StringComparison.OrdinalIgnoreCase) ||
             a.Name.Equals("Api", StringComparison.OrdinalIgnoreCase) ||
             a.Name.Equals("Web", StringComparison.OrdinalIgnoreCase)));
    }
}

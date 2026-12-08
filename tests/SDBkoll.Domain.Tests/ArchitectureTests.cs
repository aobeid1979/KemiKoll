using System.Reflection;

namespace SDBkoll.Domain.Tests;

/// <summary>
/// Guards the Clean Architecture dependency rule for the Domain layer.
/// </summary>
public class ArchitectureTests
{
    [Fact]
    public void Domain_DoesNotDependOnOtherSDBkollProjects()
    {
        // Loaded by name because the Domain project has no types yet.
        var domain = Assembly.Load("SDBkoll.Domain");

        var projectReferences = domain
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Where(name => name is not null && name.StartsWith("SDBkoll.", StringComparison.Ordinal));

        // Domain is the core of the application: it must not know about any other layer.
        Assert.Empty(projectReferences);
    }
}

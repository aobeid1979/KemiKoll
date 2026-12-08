using System.Reflection;

namespace SDBkoll.Application.Tests;

/// <summary>
/// Guards the Clean Architecture dependency rule for the Application layer.
/// </summary>
public class ArchitectureTests
{
    [Fact]
    public void Application_DependsOnlyOnDomain()
    {
        // Loaded by name because the Application project has no types yet.
        var application = Assembly.Load("SDBkoll.Application");

        var projectReferences = application
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Where(name => name is not null && name.StartsWith("SDBkoll.", StringComparison.Ordinal));

        // Application may use Domain, but never Infrastructure or Web.
        // (The compiler only records references that are actually used,
        // so Domain may not appear in the list until Application uses it.)
        Assert.All(projectReferences, name => Assert.Equal("SDBkoll.Domain", name));
    }
}

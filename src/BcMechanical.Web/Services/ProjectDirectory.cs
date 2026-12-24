using BcMechanical.Web.Models;

namespace BcMechanical.Web.Services;

public sealed class ProjectDirectory(IProjectCatalog catalog)
{
    public IReadOnlyList<Project> GetProjects() => catalog.GetProjects();

    public IReadOnlyList<Project> GetFeaturedProjects(int count = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return catalog.GetProjects().Where(project => project.Featured).Take(count).ToArray();
    }
}

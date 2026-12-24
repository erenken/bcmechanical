using BcMechanical.Web.Models;

namespace BcMechanical.Web.Services;

public interface IProjectCatalog
{
    IReadOnlyList<Project> GetProjects();
}

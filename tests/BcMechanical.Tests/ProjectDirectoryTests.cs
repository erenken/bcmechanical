using BcMechanical.Web.Models;
using BcMechanical.Web.Services;
using NSubstitute;

namespace BcMechanical.Tests;

[TestClass]
public sealed class ProjectDirectoryTests
{
    [TestMethod]
    public void GetFeaturedProjects_ReturnsOnlyFeaturedProjectsInCatalogOrder()
    {
        var regular = new Project("Community School", "school.jpg", "Institutional");
        var first = new Project("Regional Hospital", "hospital.jpg", "Healthcare", true);
        var second = new Project("College Housing", "college.jpg", "Institutional", true);
        var catalog = Substitute.For<IProjectCatalog>();
        catalog.GetProjects().Returns([regular, first, second]);
        var directory = new ProjectDirectory(catalog);

        var result = directory.GetFeaturedProjects(1);

        CollectionAssert.AreEqual(new[] { first }, result.ToArray());
        catalog.Received(1).GetProjects();
    }

    [TestMethod]
    public void GetFeaturedProjects_RejectsNegativeCount()
    {
        var catalog = Substitute.For<IProjectCatalog>();
        var directory = new ProjectDirectory(catalog);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => directory.GetFeaturedProjects(-1));
        catalog.DidNotReceive().GetProjects();
    }
}

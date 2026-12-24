using BcMechanical.Web.Models;

namespace BcMechanical.Web.Services;

public sealed class ProjectCatalog : IProjectCatalog
{
    private static readonly IReadOnlyList<Project> Projects =
    [
        new("Alro Steel", "images/projects/Alro.jpg", "Industrial"),
        new("The Edward Lowe Foundation", "images/projects/Ed Lowe.jpg", "Institutional"),
        new("Elkhart General Hospital", "images/projects/EGH.png", "Healthcare", true),
        new("ICM Products", "images/projects/ICM.jpg", "Industrial"),
        new("Journeyman Distillery", "images/projects/journeyman3.jpg", "Commercial"),
        new("Lakeland Hospital", "images/projects/LakelandEntrance.jpg", "Healthcare"),
        new("Niles Community Schools", "images/projects/Niles schools.jpg", "Institutional"),
        new("Pokagon Health and Wellness", "images/projects/Pokagon.png", "Healthcare"),
        new("Southwestern Michigan College Student Housing", "images/projects/SMC dorms.png", "Institutional", true),
        new("South Bend Regional Airport", "images/projects/South-bend-regional-airport-front.jpg", "Commercial", true),
        new("Niles-Buchanan YMCA", "images/projects/ymca-niles.jpg", "Institutional")
    ];

    public IReadOnlyList<Project> GetProjects() => Projects;
}

namespace BcMechanical.Web.Models;

public sealed record Project(string Name, string ImagePath, string Category, bool Featured = false);

namespace RecipePlanner.Models.ViewModels;

public class HomeIndexViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Recipe> LatestRecipes { get; set; } = new();
}
namespace RecipePlanner.Models;

public class Recipe
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Instructions { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<RecipeIngredient> RecipeIngredients { get; set; } = new();
}
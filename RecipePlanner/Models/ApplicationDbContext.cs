using Microsoft.EntityFrameworkCore;
using RecipePlanner.Models;

namespace RecipePlanner.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Recipe> Recipes { get; set; }

    public DbSet<Ingredient> Ingredients { get; set; }

    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Закуска" },
            new Category { Id = 2, Name = "Обяд" },
            new Category { Id = 3, Name = "Вечеря" },
            new Category { Id = 4, Name = "Десерт" }

            );
    }
}
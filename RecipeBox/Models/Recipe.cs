using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Recipe
{
    public int Id { get; set; }

    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string UserId { get; set; } = string.Empty;
    
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string Description { get; set; } = string.Empty;
    
    public List<string> Ingredients { get; set; } = new List<string>();
    
    public int PrepTimeMinutes { get; set; }
    
    public int Servings { get; set; }
    
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string? ImageUrl { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // FK
    [Required(ErrorMessage = "Selectarea unei categorii este obligatorie.")]
    public int CategoryId { get; set; }

    // PROPRIETATE DE NAVIGARE a
    public Category? Category { get; set; }
    public ApplicationUser? User { get; set; }
}
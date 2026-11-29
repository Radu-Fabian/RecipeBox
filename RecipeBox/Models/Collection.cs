using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Collection
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele colecției este obligatoriu.")]
    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string Name { get; set; } = string.Empty;

    public bool IsPublic { get; set; } = false;

    // FK to ApplicationUser
    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public ICollection<CollectionRecipe> CollectionRecipes { get; set; } = new List<CollectionRecipe>();
}
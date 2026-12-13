using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipeBox.Models;

public class Recipe : IValidatableObject{
    public int Id { get; set; }

    [StringLength(450, ErrorMessage = "Maximum length is 450 characters.")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Recipe title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Instructions are required.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingredients list is required.")]
    public List<string> Ingredients { get; set; } = new List<string>();

    [Required(ErrorMessage = "Prep time is required.")]
    [Range(1, 10000, ErrorMessage = "Prep time must be a positive integer (at least 1 minute).")]
    [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Prep time must be a positive integer (at least 1 minute).")]
    public int PrepTimeMinutes { get; set; }

    [Required(ErrorMessage = "Servings count is required.")]
    [Range(1, 1000, ErrorMessage = "Servings must be a positive integer (at least 1 serving).")]
    [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Servings must be a positive integer (at least 1 serving).")]
    public int Servings { get; set; }

    [StringLength(450, ErrorMessage = "Maximum length is 450 characters.")]
    public string? ImageUrl { get; set; }

    [StringLength(450, ErrorMessage = "Maximum length is 450 characters.")]
    public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    // FK
    [Required(ErrorMessage = "Selecting a category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecting a category is required.")]
    public int CategoryId { get; set; }

    // Navigation properties
    public Category? Category { get; set; }
    public ApplicationUser? User { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<Vote>? Votes { get; set; }
    public ICollection<CollectionRecipe>? CollectionRecipes { get; set; }
    public ICollection<RecipeTag>? RecipeTags { get; set; }

    [NotMapped]
    public int LikesCount => Votes?.Count ?? 0;

    public bool IsLikedBy(string? userId) =>
        !string.IsNullOrEmpty(userId) && (Votes?.Any(v => v.UserId == userId) ?? false);

    // Automatic validation for the ingredients list (invoked with ModelState.IsValid)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext){
        if( Ingredients is null || !Ingredients.Any(i => !string.IsNullOrWhiteSpace(i)) ){
            yield return new ValidationResult(
                "You must add at least one ingredient.",
                new[] { nameof(Ingredients) });
        }
    }
}
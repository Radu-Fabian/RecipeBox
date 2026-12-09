using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Recipe : IValidatableObject{
    public int Id { get; set; }

    [StringLength(450, ErrorMessage = "Lungimea maxima este de 450 de caractere.")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Titlul retetei este obligatoriu.")]
    [StringLength(200, ErrorMessage = "Titlul poate avea maxim 200 de caractere.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Modul de preparare este obligatoriu.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lista de ingrediente este obligatorie.")]
    public List<string> Ingredients { get; set; } = new List<string>();

    [Required(ErrorMessage = "Timpul de preparare este obligatoriu.")]
    [Range(1, 10000, ErrorMessage = "Timpul de preparare trebuie sa fie un numar intreg pozitiv (minim 1 minut).")]
    public int PrepTimeMinutes { get; set; }

    [Required(ErrorMessage = "Numarul de portii este obligatoriu.")]
    [Range(1, 1000, ErrorMessage = "Numarul de portii trebuie sa fie un numar intreg pozitiv (minim 1 portie).")]
    public int Servings { get; set; }

    [StringLength(450, ErrorMessage = "Lungimea maxima este de 450 de caractere.")]
    public string? ImageUrl { get; set; }

    [StringLength(450, ErrorMessage = "Lungimea maxima este de 450 de caractere.")]
    public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    // FK
    [Required(ErrorMessage = "Selectarea unei categorii este obligatorie.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selectarea unei categorii este obligatorie.")]
    public int CategoryId { get; set; }

    // Proprietati de navigare
    public Category? Category { get; set; }
    public ApplicationUser? User { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<Vote>? Votes { get; set; }
    public ICollection<CollectionRecipe>? CollectionRecipes { get; set; }
    public ICollection<RecipeTag>? RecipeTags { get; set; }

    // Validare automata pentru lista de ingrediente (apelata odata cu ModelState.IsValid)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext){
        if( Ingredients is null || !Ingredients.Any(i => !string.IsNullOrWhiteSpace(i)) ){
            yield return new ValidationResult(
                "Trebuie sa adaugi cel putin un ingredient.",
                new[] { nameof(Ingredients) });
        }
    }
}
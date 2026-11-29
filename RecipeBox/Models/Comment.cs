using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Comment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Conținutul comentariului este obligatoriu.")]
    [StringLength(1000, ErrorMessage = "Comentariul nu poate depăși 1000 de caractere.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // FK to Recipe
    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }

    // FK to ApplicationUser
    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Comment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment content is required.")]
    [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // FK to Recipe
    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }

    // FK to ApplicationUser
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
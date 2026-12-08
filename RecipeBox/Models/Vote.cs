using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Vote
{
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
}
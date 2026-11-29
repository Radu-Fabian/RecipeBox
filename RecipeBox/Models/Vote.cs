namespace RecipeBox.Models;

public class Vote
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
}
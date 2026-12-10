namespace RecipeBox.Models;

public class RecipeCardViewModel
{
    public required Recipe Recipe { get; init; }
    public bool IsLiked { get; init; }
    public int? RemoveFromCollectionId { get; init; }
    public bool ShowDescription { get; init; }
}

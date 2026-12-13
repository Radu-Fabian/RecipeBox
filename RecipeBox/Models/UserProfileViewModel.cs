namespace RecipeBox.Models;

public class UserProfileViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string? About { get; set; }
    public bool IsOwnProfile { get; set; }
    public string? ViewerUserId { get; set; }
    public string ActiveTab { get; set; } = "posted";

    public string FullName => $"{FirstName} {LastName}".Trim();

    public string Initials
    {
        get
        {
            var first = string.IsNullOrWhiteSpace(FirstName)
                ? string.Empty
                : FirstName.Trim()[0].ToString().ToUpperInvariant();
            var last = string.IsNullOrWhiteSpace(LastName)
                ? string.Empty
                : LastName.Trim()[0].ToString().ToUpperInvariant();
            var combined = first + last;
            return string.IsNullOrEmpty(combined) ? "?" : combined;
        }
    }

    // Extension points for upcoming features
    public IReadOnlyList<Recipe> PostedRecipes { get; set; } = Array.Empty<Recipe>();
    public IReadOnlyList<Collection> SavedCollections { get; set; } = Array.Empty<Collection>();

    public int SavedRecipesCount => SavedCollections
        .SelectMany(c => c.CollectionRecipes)
        .Select(cr => cr.RecipeId)
        .Distinct()
        .Count();
}

using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class CategoryListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RecipeCount { get; set; }
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(450, ErrorMessage = "Category name cannot exceed 450 characters.")]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;
}

public class CategoryDeleteViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RecipeCount { get; set; }
    public List<string> AffectedRecipeTitles { get; set; } = new();
}

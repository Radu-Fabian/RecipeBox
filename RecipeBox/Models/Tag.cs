using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RecipeBox.Models;

[Index(nameof(Name), IsUnique = true)]
public class Tag
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele tag-ului este obligatoriu.")]
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string Name { get; set; } = string.Empty;

    public ICollection<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();
}

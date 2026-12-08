using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RecipeBox.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Denumirea categoriei este obligatorie.")]
    
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")] 
    public string Name { get; set; } = string.Empty;
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
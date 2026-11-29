using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Prenumele este obligatoriu.")]
    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]

    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numele este obligatoriu.")]
    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string? About { get; set; }

    [StringLength(100, ErrorMessage = "Max text length is 100 characters.")]
    public string? ProfileImageUrl { get; set; }

    // Proprietăți de navigare (relații 1-la-N)
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public ICollection<Collection> Collections { get; set; } = new List<Collection>();
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]

    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string? About { get; set; }

    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    public string? ProfileImageUrl { get; set; }

    [NotMapped]
    public string DisplayName
    {
        get
        {
            var fullName = $"{FirstName} {LastName}".Trim();
            return string.IsNullOrWhiteSpace(fullName) ? "User" : fullName;
        }
    }

    // Proprietăți de navigare (relații 1-la-N)
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public ICollection<Collection> Collections { get; set; } = new List<Collection>();
}
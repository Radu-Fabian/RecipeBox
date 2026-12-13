using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class EditProfileViewModel
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(450, ErrorMessage = "Max text length is 450 characters.")]
    [Display(Name = "About")]
    public string? About { get; set; }

    public string? CurrentProfileImageUrl { get; set; }

    [Display(Name = "Profile Picture")]
    public IFormFile? ProfileImageFile { get; set; }

    [Display(Name = "Remove current profile picture")]
    public bool RemoveProfileImage { get; set; }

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
}

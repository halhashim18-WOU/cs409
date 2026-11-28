using System.ComponentModel.DataAnnotations;

namespace HW2.Web.Models.ViewModels;

public sealed class ActorCreateViewModel
{
    [Display(Name = "JustWatch person ID")]
    [Required(ErrorMessage = "Enter a JustWatch person ID.")]
    [Range(1, int.MaxValue, ErrorMessage = "Enter a positive JustWatch person ID.")]
    public int? JustWatchPersonId { get; set; }

    [Display(Name = "Actor name")]
    [Required(ErrorMessage = "Enter the actor's name.")]
    [StringLength(50, ErrorMessage = "The actor's name cannot exceed 50 characters.")]
    public string FullName { get; set; } = string.Empty;
}

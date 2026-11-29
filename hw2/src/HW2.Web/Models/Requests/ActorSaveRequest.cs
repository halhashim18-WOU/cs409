using System.ComponentModel.DataAnnotations;

namespace HW2.Web.Models.Requests;

public sealed class ActorSaveRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Enter a positive JustWatch person ID.")]
    public int JustWatchPersonId { get; init; }

    [Required(ErrorMessage = "Enter the actor's name.")]
    [StringLength(50, ErrorMessage = "The actor's name cannot exceed 50 characters.")]
    public string FullName { get; init; } = string.Empty;
}

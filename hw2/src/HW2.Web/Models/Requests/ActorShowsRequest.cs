using System.ComponentModel.DataAnnotations;

namespace HW2.Web.Models.Requests;

// Validates the selected actor ID before it reaches the repository.
public sealed class ActorShowsRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "A valid actor ID is required.")]
    public int PersonId { get; init; }
}

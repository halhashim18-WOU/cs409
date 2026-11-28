namespace HW2.Web.Models.Dtos;

// Defines only the show details the actor-search page needs to display.
public sealed class ActorShowResultDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string ShowType { get; init; } = string.Empty;

    public string? AgeCertification { get; init; }

    public int ReleaseYear { get; init; }

    public int Runtime { get; init; }

    public double? ImdbScore { get; init; }

    public double? TmdbScore { get; init; }

    public List<string> Directors { get; init; } = [];
}

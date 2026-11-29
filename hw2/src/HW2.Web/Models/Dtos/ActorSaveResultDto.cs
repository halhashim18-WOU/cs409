namespace HW2.Web.Models.Dtos;

public sealed record ActorSaveResultDto(
    int Id,
    int JustWatchPersonId,
    string FullName,
    bool Created);

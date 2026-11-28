using HW2.Web.Models;
using HW2.Web.Models.Dtos;

namespace HW2.Web.DAL.Abstract;

public interface IShowRepository : IRepository<Show>
{
    (int show, int movie, int tv) NumberOfShowsByType();

    Show? ShowWithHighestTMDBPopularity();

    Show? ShowWithMostIMDBVotes();

    IReadOnlyList<string> AvailableGenres();

    DirectorShowSummary? DirectorWithMostShows();

    Task<IReadOnlyList<ActorShowResultDto>> ShowsForActorAsync(
        int personId,
        CancellationToken cancellationToken = default);
}

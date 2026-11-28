using HW2.Web.DAL.Abstract;
using HW2.Web.Data;
using HW2.Web.Models;
using HW2.Web.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HW2.Web.DAL.Concrete;

public class ShowRepository : Repository<Show>, IShowRepository
{
    private readonly DbSet<Show> _shows;

    public ShowRepository(StreamingDbContext context) : base(context)
    {
        _shows = context.Shows;
    }

    public (int show, int movie, int tv) NumberOfShowsByType()
    {
        var counts = _shows
            .GroupBy(show => show.ShowType.ShowTypeIdentifier)
            .Select(group => new { Type = group.Key, Count = group.Count() })
            .ToDictionary(item => item.Type, item => item.Count);

        return (
            _shows.Count(),
            counts.GetValueOrDefault("MOVIE"),
            counts.GetValueOrDefault("SHOW"));
    }

    // Ignore missing values and use ID as a deterministic tie-breaker.
    public Show? ShowWithHighestTMDBPopularity()
    {
        return _shows
            .AsNoTracking()
            .Where(show => show.TmdbPopularity != null)
            .OrderByDescending(show => show.TmdbPopularity)
            .ThenBy(show => show.Id)
            .FirstOrDefault();
    }

    public Show? ShowWithMostIMDBVotes()
    {
        return _shows
            .AsNoTracking()
            .Where(show => show.ImdbVotes != null)
            .OrderByDescending(show => show.ImdbVotes)
            .ThenBy(show => show.Id)
            .FirstOrDefault();
    }

    public IReadOnlyList<string> AvailableGenres()
    {
        return _shows
            .AsNoTracking()
            .SelectMany(show => show.GenreAssignments)
            .Select(assignment => assignment.Genre.GenreString)
            .Distinct()
            .OrderBy(genre => genre)
            .ToList();
    }

    // Filter to director credits and count distinct shows so acting credits do not affect the result.
    public DirectorShowSummary? DirectorWithMostShows()
    {
        var director = _shows
            .AsNoTracking()
            .SelectMany(
                show => show.Credits.Where(credit => credit.Role.RoleName == "DIRECTOR"),
                (show, credit) => new
                {
                    credit.PersonId,
                    credit.Person.FullName,
                    ShowId = show.Id
                })
            .GroupBy(item => new { item.PersonId, item.FullName })
            .Select(group => new
            {
                group.Key.PersonId,
                group.Key.FullName,
                ShowCount = group.Select(item => item.ShowId).Distinct().Count()
            })
            .OrderByDescending(item => item.ShowCount)
            .ThenBy(item => item.FullName)
            .ThenBy(item => item.PersonId)
            .FirstOrDefault();

        if (director is null)
        {
            return null;
        }

        // Fetch the winning director's titles separately in a stable display order.
        var showTitles = _shows
            .AsNoTracking()
            .Where(show => show.Credits.Any(credit =>
                credit.PersonId == director.PersonId &&
                credit.Role.RoleName == "DIRECTOR"))
            .OrderBy(show => show.Title)
            .ThenBy(show => show.Id)
            .Select(show => show.Title)
            .ToList();

        return new DirectorShowSummary(director.FullName, showTitles);
    }

    // Find shows where the selected person has an ACTOR credit and return the HW3 display fields.
    public async Task<IReadOnlyList<ActorShowResultDto>> ShowsForActorAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        return await _shows
            .AsNoTracking()
            .Where(show => show.Credits.Any(credit =>
                credit.PersonId == personId &&
                credit.Role.RoleName == "ACTOR"))
            .OrderBy(show => show.ReleaseYear)
            .ThenBy(show => show.Title)
            .ThenBy(show => show.Id)
            .Select(show => new ActorShowResultDto
            {
                Id = show.Id,
                Title = show.Title,
                Description = show.Description,
                ShowType = show.ShowType.ShowTypeIdentifier,
                AgeCertification = show.AgeCertification == null
                    ? null
                    : show.AgeCertification.CertificationIdentifier,
                ReleaseYear = show.ReleaseYear,
                Runtime = show.Runtime,
                ImdbScore = show.ImdbScore,
                TmdbScore = show.TmdbScore,
                Directors = show.Credits
                    .Where(credit => credit.Role.RoleName == "DIRECTOR")
                    .Select(credit => credit.Person.FullName)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }
}

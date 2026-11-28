using HW2.Web.DAL.Abstract;
using HW2.Web.Models.Dtos;
using HW2.Web.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace HW2.Web.Controllers.Api;

[ApiController]
[Route("api/actor")]
public class ShowsController : ControllerBase
{
    private readonly IShowRepository _showRepository;

    public ShowsController(IShowRepository showRepository)
    {
        _showRepository = showRepository;
    }

    [HttpGet("shows")]
    [ProducesResponseType<IReadOnlyList<ActorShowResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ActorShowResultDto>>> Shows(
        [FromQuery] ActorShowsRequest request,
        CancellationToken cancellationToken)
    {
        var shows = await _showRepository.ShowsForActorAsync(
            request.PersonId,
            cancellationToken);

        return Ok(shows);
    }
}

using HW2.Web.DAL.Abstract;
using HW2.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HW2.Web.Controllers.Admin;

[Route("admin/actor")]
public class ActorController : Controller
{
    private readonly IPersonRepository _personRepository;

    public ActorController(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new ActorCreateViewModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ActorCreateViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _personRepository.SaveActorAsync(
            model.JustWatchPersonId!.Value,
            model.FullName,
            cancellationToken);

        TempData["ActorSaveMessage"] = result.Created
            ? $"Created {result.FullName}."
            : $"Updated the actor with JustWatch ID {result.JustWatchPersonId} to {result.FullName}.";

        return RedirectToAction(nameof(Create));
    }
}

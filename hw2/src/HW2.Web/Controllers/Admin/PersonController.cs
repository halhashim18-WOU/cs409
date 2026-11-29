using Microsoft.AspNetCore.Mvc;

namespace HW2.Web.Controllers.Admin;

[Route("admin/person")]
public class PersonController : Controller
{
    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }
}

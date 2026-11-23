using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

namespace RoomieApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OverviewController : ControllerBase
{
    private readonly OverviewRepository _repository;

    public OverviewController(OverviewRepository repository)
    {
        _repository = repository;
    }

    // GET: api/Overview                  -> alle opgaver med navne
    // GET: api/Overview?status=Pending   -> kun dem der mangler at blive lavet
    [HttpGet]
    public ActionResult<IEnumerable<ChoreAssignment>> GetAssignments([FromQuery] string? status)
    {
        return Ok(_repository.GetAssignments(status));
    }

    // GET: api/Overview/summary  -> hvor mange opgaver hver roomie har klaret/mangler
    [HttpGet("summary")]
    public ActionResult<IEnumerable<TenantSummary>> GetSummary()
    {
        return Ok(_repository.GetSummary());
    }
}

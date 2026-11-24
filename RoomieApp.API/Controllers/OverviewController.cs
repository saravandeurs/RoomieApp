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
    protected OverviewRepository Repository { get; }
    public OverviewController(OverviewRepository repository)
    {
        Repository = repository;
    }

    // All chores with names, e.g. GET api/Overview or GET api/Overview?status=Pending
    [HttpGet]
    public ActionResult<IEnumerable<ChoreAssignment>> GetAssignments([FromQuery] string? status)
    {
        return Ok(Repository.GetAssignments(status));
    }

    // How many chores each roommate has completed, pending or overdue
    [HttpGet("summary")]
    public ActionResult<IEnumerable<TenantSummary>> GetSummary()
    {
        return Ok(Repository.GetSummary());
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

namespace RoomieApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class HouseholdController : ControllerBase
{
    protected HouseholdRepository Repository { get; }
    public HouseholdController(HouseholdRepository repository)
    {
        Repository = repository;
    }

    [HttpGet("{id}")]
    public ActionResult<Household> GetHousehold([FromRoute] string id)
    {
        Household? household = Repository.GetHouseholdById(id);
        if (household == null)
        {
            return NotFound();
        }
        return Ok(household);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Household>> GetHouseholds()
    {
        return Ok(Repository.GetHouseholds());
    }
}

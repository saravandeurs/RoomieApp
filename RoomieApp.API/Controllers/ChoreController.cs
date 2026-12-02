using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Npgsql;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

namespace RoomieApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ChoreController : ControllerBase
{
    private static readonly string[] Frequencies = { "Daily", "Weekly", "Monthly", "Yearly" };

    protected ChoreRepository Repository { get; }
    public ChoreController(ChoreRepository repository)
    {
        Repository = repository;
    }

    [HttpGet("{id}")]
    public ActionResult<Chore> GetChore([FromRoute] string id)
    {
        Chore? chore = Repository.GetChoreById(id);
        if (chore == null)
        {
            return NotFound();
        }
        return Ok(chore);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Chore>> GetChores()
    {
        return Ok(Repository.GetChores());
    }

    [HttpPost]
    public ActionResult CreateChore([FromBody] Chore chore)
    {
        if (chore == null)
        {
            return BadRequest("Chore info not correct");
        }
        // Server-side validation (L7): the same rules as the Angular form and the database
        if (chore.Points < 1 || chore.Points > 5)
        {
            return BadRequest("Points must be between 1 and 5");
        }
        if (!Frequencies.Contains(chore.Frequency))
        {
            return BadRequest("Frequency must be Daily, Weekly, Monthly or Yearly");
        }
        if (string.IsNullOrEmpty(chore.HouseholdId))
        {
            return BadRequest("Household is required");
        }
        try
        {
            string? newId = Repository.InsertChore(chore);
            if (newId != null)
            {
                // Send the saved chore back, so the caller knows which id the database gave it
                chore.ChoreId = newId;
                return Ok(chore);
            }
            return BadRequest();
        }
        catch (PostgresException ex)
        {
            // For example if the id already exists: a readable 400 instead of a 500
            return BadRequest(ex.MessageText);
        }
    }

    [HttpPut]
    public ActionResult UpdateChore([FromBody] Chore chore)
    {
        if (chore == null)
        {
            return BadRequest("Chore info not correct");
        }
        if (chore.Points < 1 || chore.Points > 5)
        {
            return BadRequest("Points must be between 1 and 5");
        }
        // Same rules as when a chore is created
        if (!Frequencies.Contains(chore.Frequency))
        {
            return BadRequest("Frequency must be Daily, Weekly, Monthly or Yearly");
        }
        if (string.IsNullOrEmpty(chore.HouseholdId))
        {
            return BadRequest("Household is required");
        }
        Chore? existingChore = Repository.GetChoreById(chore.ChoreId);
        if (existingChore == null)
        {
            return NotFound($"Chore with id {chore.ChoreId} not found");
        }
        bool status = Repository.UpdateChore(chore);
        if (status)
        {
            return Ok();
        }
        return BadRequest("Something went wrong");
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteChore([FromRoute] string id)
    {
        Chore? existingChore = Repository.GetChoreById(id);
        if (existingChore == null)
        {
            return NotFound($"Chore with id {id} not found");
        }
        bool status = Repository.DeleteChore(id);
        if (status)
        {
            return NoContent();
        }
        return BadRequest($"Unable to delete chore with id {id}");
    }
}

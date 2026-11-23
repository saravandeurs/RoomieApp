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
    private readonly ChoreRepository _repository;

    public ChoreController(ChoreRepository repository)
    {
        _repository = repository;
    }

    // GET: api/Chore
    [HttpGet]
    public ActionResult<IEnumerable<Chore>> GetChores()
    {
        return Ok(_repository.GetChores());
    }

    // GET: api/Chore/C001
    [HttpGet("{id}")]
    public ActionResult<Chore> GetChore(string id)
    {
        var chore = _repository.GetChoreById(id);
        if (chore == null) return NotFound($"Chore med id '{id}' findes ikke.");
        return Ok(chore);
    }

    // POST: api/Chore
    [HttpPost]
    public ActionResult Post([FromBody] Chore chore)
    {
        try
        {
            _repository.InsertChore(chore);
            return Ok();
        }
        catch (PostgresException ex)
        {
            // Fx hvis frequency ikke er Daily/Weekly/Monthly/Yearly
            return BadRequest(ex.MessageText);
        }
    }

    // PUT: api/Chore
    [HttpPut]
    public ActionResult Put([FromBody] Chore chore)
    {
        try
        {
            bool updated = _repository.UpdateChore(chore);
            if (!updated) return NotFound($"Chore med id '{chore.ChoreId}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }

    // DELETE: api/Chore/C001
    [HttpDelete("{id}")]
    public ActionResult Delete(string id)
    {
        try
        {
            bool deleted = _repository.DeleteChore(id);
            if (!deleted) return NotFound($"Chore med id '{id}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }
}

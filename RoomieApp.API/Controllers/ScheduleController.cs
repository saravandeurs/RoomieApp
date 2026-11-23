using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Npgsql;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

namespace RoomieApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly ScheduleRepository _repository;

    public ScheduleController(ScheduleRepository repository)
    {
        _repository = repository;
    }

    // GET: api/Schedule
    [HttpGet]
    public ActionResult<IEnumerable<Schedule>> GetSchedules()
    {
        return Ok(_repository.GetSchedules());
    }

    // GET: api/Schedule/S001
    [HttpGet("{id}")]
    public ActionResult<Schedule> GetSchedule(string id)
    {
        var schedule = _repository.GetScheduleById(id);
        if (schedule == null) return NotFound($"Schedule med id '{id}' findes ikke.");
        return Ok(schedule);
    }

    // GET: api/Schedule/tenant/T001  -> alle opgaver for én roomie
    [HttpGet("tenant/{tenantId}")]
    public ActionResult<IEnumerable<Schedule>> GetSchedulesForTenant(string tenantId)
    {
        return Ok(_repository.GetSchedulesByTenant(tenantId));
    }

    // POST: api/Schedule
    [HttpPost]
    public ActionResult Post([FromBody] Schedule schedule)
    {
        try
        {
            _repository.InsertSchedule(schedule);
            return Ok();
        }
        catch (PostgresException ex)
        {
            // Fx hvis tenant/chore ikke findes (foreign key) eller status er ugyldig
            return BadRequest(ex.MessageText);
        }
    }

    // PUT: api/Schedule
    [HttpPut]
    public ActionResult Put([FromBody] Schedule schedule)
    {
        try
        {
            bool updated = _repository.UpdateSchedule(schedule);
            if (!updated) return NotFound($"Schedule med id '{schedule.ScheduleId}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }

    // PUT: api/Schedule/S002/complete  -> markér en opgave som klaret
    [HttpPut("{id}/complete")]
    public ActionResult MarkAsCompleted(string id)
    {
        bool updated = _repository.SetStatus(id, "Completed");
        if (!updated) return NotFound($"Schedule med id '{id}' findes ikke.");
        return Ok();
    }

    // DELETE: api/Schedule/S001
    [HttpDelete("{id}")]
    public ActionResult Delete(string id)
    {
        try
        {
            bool deleted = _repository.DeleteSchedule(id);
            if (!deleted) return NotFound($"Schedule med id '{id}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }
}

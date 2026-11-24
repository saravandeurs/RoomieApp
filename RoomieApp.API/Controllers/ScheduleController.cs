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
    private static readonly string[] Statuses = { "Pending", "Completed", "Overdue" };

    protected ScheduleRepository Repository { get; }
    public ScheduleController(ScheduleRepository repository)
    {
        Repository = repository;
    }

    [HttpGet("{id}")]
    public ActionResult<Schedule> GetSchedule([FromRoute] string id)
    {
        Schedule? schedule = Repository.GetScheduleById(id);
        if (schedule == null)
        {
            return NotFound();
        }
        return Ok(schedule);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Schedule>> GetSchedules()
    {
        return Ok(Repository.GetSchedules());
    }

    // All chores for one roommate, e.g. GET api/Schedule/tenant/T001
    [HttpGet("tenant/{tenantId}")]
    public ActionResult<IEnumerable<Schedule>> GetSchedulesForTenant([FromRoute] string tenantId)
    {
        return Ok(Repository.GetSchedulesByTenant(tenantId));
    }

    [HttpPost]
    public ActionResult Post([FromBody] Schedule schedule)
    {
        if (schedule == null)
        {
            return BadRequest("Schedule info not correct");
        }
        if (!Statuses.Contains(schedule.Status))
        {
            return BadRequest("Status must be Pending, Completed or Overdue");
        }
        try
        {
            bool status = Repository.InsertSchedule(schedule);
            if (status)
            {
                return Ok();
            }
            return BadRequest();
        }
        catch (PostgresException ex)
        {
            // For example if the roommate or chore does not exist (foreign key)
            return BadRequest(ex.MessageText);
        }
    }

    [HttpPut]
    public ActionResult UpdateSchedule([FromBody] Schedule schedule)
    {
        if (schedule == null)
        {
            return BadRequest("Schedule info not correct");
        }
        Schedule? existingSchedule = Repository.GetScheduleById(schedule.ScheduleId);
        if (existingSchedule == null)
        {
            return NotFound($"Schedule with id {schedule.ScheduleId} not found");
        }
        bool status = Repository.UpdateSchedule(schedule);
        if (status)
        {
            return Ok();
        }
        return BadRequest("Something went wrong");
    }

    // Mark a chore as done, e.g. PUT api/Schedule/S002/complete
    [HttpPut("{id}/complete")]
    public ActionResult MarkAsCompleted([FromRoute] string id)
    {
        Schedule? existingSchedule = Repository.GetScheduleById(id);
        if (existingSchedule == null)
        {
            return NotFound($"Schedule with id {id} not found");
        }
        bool status = Repository.SetStatus(id, "Completed");
        if (status)
        {
            return Ok();
        }
        return BadRequest("Something went wrong");
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteSchedule([FromRoute] string id)
    {
        Schedule? existingSchedule = Repository.GetScheduleById(id);
        if (existingSchedule == null)
        {
            return NotFound($"Schedule with id {id} not found");
        }
        bool status = Repository.DeleteSchedule(id);
        if (status)
        {
            return NoContent();
        }
        return BadRequest($"Unable to delete schedule with id {id}");
    }
}

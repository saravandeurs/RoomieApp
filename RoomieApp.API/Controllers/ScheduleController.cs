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
    // Needed to check that the roommate and the chore belong to the same household
    protected TenantRepository TenantRepository { get; }
    protected ChoreRepository ChoreRepository { get; }
    public ScheduleController(ScheduleRepository repository, TenantRepository tenantRepository, ChoreRepository choreRepository)
    {
        Repository = repository;
        TenantRepository = tenantRepository;
        ChoreRepository = choreRepository;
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
    public ActionResult CreateSchedule([FromBody] Schedule schedule)
    {
        if (schedule == null)
        {
            return BadRequest("Schedule info not correct");
        }
        if (!Statuses.Contains(schedule.Status))
        {
            return BadRequest("Status must be Pending, Completed or Overdue");
        }
        // The API must enforce the same household rule as the Angular app,
        // because the API can also be called without the frontend (e.g. Postman or PowerShell)
        if (schedule.TenantId != null && schedule.ChoreId != null)
        {
            Tenant? tenant = TenantRepository.GetTenantById(schedule.TenantId);
            Chore? chore = ChoreRepository.GetChoreById(schedule.ChoreId);
            if (tenant == null || chore == null)
            {
                return BadRequest("Roommate or chore does not exist");
            }
            if (tenant.HouseholdId != chore.HouseholdId)
            {
                return BadRequest("Roommate and chore must belong to the same household");
            }
        }
        try
        {
            string? newId = Repository.InsertSchedule(schedule);
            if (newId != null)
            {
                // Send the saved schedule back, so the caller knows which id the database gave it
                schedule.ScheduleId = newId;
                return Ok(schedule);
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
        if (!Statuses.Contains(schedule.Status))
        {
            return BadRequest("Status must be Pending, Completed or Overdue");
        }
        // The API must enforce the same household rule as the Angular app,
        // because the API can also be called without the frontend (e.g. Postman or PowerShell)
        if (schedule.TenantId != null && schedule.ChoreId != null)
        {
            Tenant? tenant = TenantRepository.GetTenantById(schedule.TenantId);
            Chore? chore = ChoreRepository.GetChoreById(schedule.ChoreId);
            if (tenant == null || chore == null)
            {
                return BadRequest("Roommate or chore does not exist");
            }
            if (tenant.HouseholdId != chore.HouseholdId)
            {
                return BadRequest("Roommate and chore must belong to the same household");
            }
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

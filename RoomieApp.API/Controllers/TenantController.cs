using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Npgsql;
using RoomieApp.Model.Entities;
using RoomieApp.Model.Repositories;

namespace RoomieApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "admin")]
public class TenantController : ControllerBase
{
    protected TenantRepository Repository { get; }
    public TenantController(TenantRepository repository)
    {
        Repository = repository;
    }

    [HttpGet("{id}")]
    public ActionResult<Tenant> GetTenant([FromRoute] string id)
    {
        Tenant? tenant = Repository.GetTenantById(id);
        if (tenant == null)
        {
            return NotFound();
        }
        return Ok(tenant);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Tenant>> GetTenants()
    {
        return Ok(Repository.GetTenants());
    }

    [HttpPost]
    public ActionResult CreateTenant([FromBody] Tenant tenant)
    {
        if (tenant == null)
        {
            return BadRequest("Tenant info not correct");
        }
        if (tenant.Name.Length < 2)
        {
            return BadRequest("Name must be at least 2 characters");
        }
        if (!tenant.Email.Contains('@'))
        {
            return BadRequest("Email is not valid");
        }
        if (string.IsNullOrEmpty(tenant.HouseholdId))
        {
            return BadRequest("Household is required");
        }
        try
        {
            string? newId = Repository.InsertTenant(tenant);
            if (newId != null)
            {
                // Send the saved tenant back, so the caller knows which id the database gave it
                tenant.TenantId = newId;
                return Ok(tenant);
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
    public ActionResult UpdateTenant([FromBody] Tenant tenant)
    {
        if (tenant == null)
        {
            return BadRequest("Tenant info not correct");
        }
        // Same rules as when a roommate is created
        if (tenant.Name.Length < 2)
        {
            return BadRequest("Name must be at least 2 characters");
        }
        if (!tenant.Email.Contains('@'))
        {
            return BadRequest("Email is not valid");
        }
        if (string.IsNullOrEmpty(tenant.HouseholdId))
        {
            return BadRequest("Household is required");
        }
        Tenant? existingTenant = Repository.GetTenantById(tenant.TenantId);
        if (existingTenant == null)
        {
            return NotFound($"Tenant with id {tenant.TenantId} not found");
        }
        // You do not switch household, you leave one: leaving = deleting the roommate,
        // which makes their open chores unassigned (on delete set null in the database)
        if (existingTenant.HouseholdId != tenant.HouseholdId)
        {
            return BadRequest("A roommate cannot change household. Delete the roommate and add them to the new household.");
        }
        bool status = Repository.UpdateTenant(tenant);
        if (status)
        {
            return Ok();
        }
        return BadRequest("Something went wrong");
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteTenant([FromRoute] string id)
    {
        Tenant? existingTenant = Repository.GetTenantById(id);
        if (existingTenant == null)
        {
            return NotFound($"Tenant with id {id} not found");
        }
        bool status = Repository.DeleteTenant(id);
        if (status)
        {
            return NoContent();
        }
        return BadRequest($"Unable to delete tenant with id {id}");
    }
}

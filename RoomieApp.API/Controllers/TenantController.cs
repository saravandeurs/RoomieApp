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
    private readonly TenantRepository _repository;

    public TenantController(TenantRepository repository)
    {
        _repository = repository;
    }

    // GET: api/Tenant
    [HttpGet]
    public ActionResult<IEnumerable<Tenant>> GetTenants()
    {
        return Ok(_repository.GetTenants());
    }

    // GET: api/Tenant/T001
    [HttpGet("{id}")]
    public ActionResult<Tenant> GetTenant(string id)
    {
        var tenant = _repository.GetTenantById(id);
        if (tenant == null) return NotFound($"Tenant med id '{id}' findes ikke.");
        return Ok(tenant);
    }

    // POST: api/Tenant
    [HttpPost]
    public ActionResult Post([FromBody] Tenant tenant)
    {
        try
        {
            _repository.InsertTenant(tenant);
            return Ok();
        }
        catch (PostgresException ex)
        {
            // Fx hvis id'et allerede findes. Giver en læsbar 400-fejl i stedet for en 500.
            return BadRequest(ex.MessageText);
        }
    }

    // PUT: api/Tenant
    [HttpPut]
    public ActionResult Put([FromBody] Tenant tenant)
    {
        try
        {
            bool updated = _repository.UpdateTenant(tenant);
            if (!updated) return NotFound($"Tenant med id '{tenant.TenantId}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }

    // DELETE: api/Tenant/T001
    [HttpDelete("{id}")]
    public ActionResult Delete(string id)
    {
        try
        {
            bool deleted = _repository.DeleteTenant(id);
            if (!deleted) return NotFound($"Tenant med id '{id}' findes ikke.");
            return Ok();
        }
        catch (PostgresException ex)
        {
            return BadRequest(ex.MessageText);
        }
    }
}

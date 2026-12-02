using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

public class TenantRepository : BaseRepository
{
    public TenantRepository(IConfiguration configuration) : base(configuration) { }

    public virtual List<Tenant> GetTenants()
    {
        // "using" closes the connection automatically (same as try/finally + Close)
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
select t.*, h.name as household_name
from tenant t
join household h on h.household_id = t.household_id
order by t.tenant_id";

        var tenants = new List<Tenant>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            tenants.Add(ReadTenant(data));
        }
        return tenants;
    }

    public virtual Tenant? GetTenantById(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
select t.*, h.name as household_name
from tenant t
join household h on h.household_id = t.household_id
where t.tenant_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);

        using var data = GetData(dbConn, cmd);
        return data.Read() ? ReadTenant(data) : null;
    }

    // Returns the new id that the database created, or null if nothing was saved
    public virtual string? InsertTenant(Tenant t)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
insert into tenant (household_id, name, email, moveindate)
values (@householdid, @name, @email, @moveindate)
returning tenant_id";
        // tenant_id is left out: the database creates it (see roomiefun.sql)
        cmd.Parameters.AddWithValue("@householdid", NpgsqlDbType.Varchar, t.HouseholdId);
        cmd.Parameters.AddWithValue("@name", NpgsqlDbType.Varchar, t.Name);
        cmd.Parameters.AddWithValue("@email", NpgsqlDbType.Varchar, t.Email);
        cmd.Parameters.AddWithValue("@moveindate", NpgsqlDbType.Date, t.MoveInDate);
        return InsertDataReturningId(dbConn, cmd);
    }

    public virtual bool UpdateTenant(Tenant t)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
update tenant set
    household_id = @householdid,
    name = @name,
    email = @email,
    moveindate = @moveindate
where tenant_id = @id";
        cmd.Parameters.AddWithValue("@name", NpgsqlDbType.Varchar, t.Name);
        cmd.Parameters.AddWithValue("@email", NpgsqlDbType.Varchar, t.Email);
        cmd.Parameters.AddWithValue("@moveindate", NpgsqlDbType.Date, t.MoveInDate);
        cmd.Parameters.AddWithValue("@householdid", NpgsqlDbType.Varchar, t.HouseholdId);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, t.TenantId);
        return UpdateData(dbConn, cmd);
    }

    public virtual bool DeleteTenant(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "delete from tenant where tenant_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);
        return DeleteData(dbConn, cmd);
    }

    // Turns one row from the database into a Tenant object.
    // Note: PostgreSQL stores column names in lowercase (moveInDate -> moveindate).
    private static Tenant ReadTenant(NpgsqlDataReader data)
    {
        return new Tenant
        {
            TenantId = (string)data["tenant_id"],
            HouseholdId = (string)data["household_id"],
            HouseholdName = data["household_name"] as string,
            Name = data["name"] as string ?? "",
            Email = data["email"] as string ?? "",
            MoveInDate = DateOnly.FromDateTime((DateTime)data["moveindate"])
        };
    }
}

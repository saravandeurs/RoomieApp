using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

public class TenantRepository : BaseRepository
{
    public TenantRepository(IConfiguration configuration) : base(configuration) { }

    public List<Tenant> GetTenants()
    {
        // "using" lukker forbindelsen automatisk (samme som try/finally + Close)
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from tenant order by tenant_id";

        var tenants = new List<Tenant>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            tenants.Add(ReadTenant(data));
        }
        return tenants;
    }

    public Tenant? GetTenantById(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from tenant where tenant_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);

        using var data = GetData(dbConn, cmd);
        return data.Read() ? ReadTenant(data) : null;
    }

    public bool InsertTenant(Tenant t)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
insert into tenant (tenant_id, name, email, moveindate)
values (@id, @name, @email, @moveindate)";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, t.TenantId);
        cmd.Parameters.AddWithValue("@name", NpgsqlDbType.Varchar, t.Name);
        cmd.Parameters.AddWithValue("@email", NpgsqlDbType.Varchar, t.Email);
        cmd.Parameters.AddWithValue("@moveindate", NpgsqlDbType.Date, t.MoveInDate);
        return InsertData(dbConn, cmd);
    }

    public bool UpdateTenant(Tenant t)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
update tenant set
    name = @name,
    email = @email,
    moveindate = @moveindate
where tenant_id = @id";
        cmd.Parameters.AddWithValue("@name", NpgsqlDbType.Varchar, t.Name);
        cmd.Parameters.AddWithValue("@email", NpgsqlDbType.Varchar, t.Email);
        cmd.Parameters.AddWithValue("@moveindate", NpgsqlDbType.Date, t.MoveInDate);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, t.TenantId);
        return UpdateData(dbConn, cmd);
    }

    public bool DeleteTenant(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "delete from tenant where tenant_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);
        return DeleteData(dbConn, cmd);
    }

    // Laver én række fra databasen om til et Tenant-objekt.
    // Bemærk: PostgreSQL gemmer kolonnenavne med små bogstaver (moveInDate -> moveindate).
    private static Tenant ReadTenant(NpgsqlDataReader data)
    {
        return new Tenant
        {
            TenantId = (string)data["tenant_id"],
            Name = data["name"] as string ?? "",
            Email = data["email"] as string ?? "",
            MoveInDate = DateOnly.FromDateTime((DateTime)data["moveindate"])
        };
    }
}

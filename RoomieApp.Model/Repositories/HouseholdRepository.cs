using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

// Households are only read by the app (for dropdowns and names), so there is no insert/update/delete here
public class HouseholdRepository : BaseRepository
{
    public HouseholdRepository(IConfiguration configuration) : base(configuration) { }

    public virtual List<Household> GetHouseholds()
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from household order by household_id";

        var households = new List<Household>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            households.Add(ReadHousehold(data));
        }
        return households;
    }

    public virtual Household? GetHouseholdById(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from household where household_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);

        using var data = GetData(dbConn, cmd);
        return data.Read() ? ReadHousehold(data) : null;
    }

    private static Household ReadHousehold(NpgsqlDataReader data)
    {
        return new Household
        {
            HouseholdId = (string)data["household_id"],
            Name = data["name"] as string ?? "",
            Address = data["address"] as string
        };
    }
}

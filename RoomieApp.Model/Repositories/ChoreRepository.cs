using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

public class ChoreRepository : BaseRepository
{
    public ChoreRepository(IConfiguration configuration) : base(configuration) { }

    public virtual List<Chore> GetChores()
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
select c.*, h.name as household_name
from chore c
join household h on h.household_id = c.household_id
order by c.chore_id";

        var chores = new List<Chore>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            chores.Add(ReadChore(data));
        }
        return chores;
    }

    public virtual Chore? GetChoreById(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
select c.*, h.name as household_name
from chore c
join household h on h.household_id = c.household_id
where c.chore_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);

        using var data = GetData(dbConn, cmd);
        return data.Read() ? ReadChore(data) : null;
    }

    public virtual bool InsertChore(Chore c)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
insert into chore (chore_id, description, room_name, frequency, points, household_id)
values (@id, @description, @roomname, @frequency, @points, @householdid)";
        cmd.Parameters.AddWithValue("@householdid", NpgsqlDbType.Varchar, c.HouseholdId);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, c.ChoreId);
        cmd.Parameters.AddWithValue("@description", NpgsqlDbType.Varchar, c.Description);
        cmd.Parameters.AddWithValue("@roomname", NpgsqlDbType.Varchar, c.RoomName);
        cmd.Parameters.AddWithValue("@frequency", NpgsqlDbType.Varchar, c.Frequency);
        cmd.Parameters.AddWithValue("@points", NpgsqlDbType.Integer, c.Points);
        return InsertData(dbConn, cmd);
    }

    public virtual bool UpdateChore(Chore c)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
update chore set
    description = @description,
    room_name = @roomname,
    frequency = @frequency,
    points = @points,
    household_id = @householdid
where chore_id = @id";
        cmd.Parameters.AddWithValue("@householdid", NpgsqlDbType.Varchar, c.HouseholdId);
        cmd.Parameters.AddWithValue("@description", NpgsqlDbType.Varchar, c.Description);
        cmd.Parameters.AddWithValue("@roomname", NpgsqlDbType.Varchar, c.RoomName);
        cmd.Parameters.AddWithValue("@frequency", NpgsqlDbType.Varchar, c.Frequency);
        cmd.Parameters.AddWithValue("@points", NpgsqlDbType.Integer, c.Points);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, c.ChoreId);
        return UpdateData(dbConn, cmd);
    }

    public virtual bool DeleteChore(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "delete from chore where chore_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);
        return DeleteData(dbConn, cmd);
    }

    private static Chore ReadChore(NpgsqlDataReader data)
    {
        return new Chore
        {
            ChoreId = (string)data["chore_id"],
            Description = data["description"] as string ?? "",
            RoomName = data["room_name"] as string ?? "",
            Frequency = data["frequency"] as string ?? "",
            Points = data["points"] is int p ? p : 1,
            HouseholdId = (string)data["household_id"],
            HouseholdName = data["household_name"] as string
        };
    }
}
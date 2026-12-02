using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

public class ScheduleRepository : BaseRepository
{
    public ScheduleRepository(IConfiguration configuration) : base(configuration) { }

    public virtual List<Schedule> GetSchedules()
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from schedule order by duedate";
        return ReadSchedules(dbConn, cmd);
    }

    // All chores for one roommate, e.g. T001
    public virtual List<Schedule> GetSchedulesByTenant(string tenantId)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from schedule where tenant_id = @tenantid order by duedate";
        cmd.Parameters.AddWithValue("@tenantid", NpgsqlDbType.Varchar, tenantId);
        return ReadSchedules(dbConn, cmd);
    }

    public virtual Schedule? GetScheduleById(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "select * from schedule where schedule_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);

        using var data = GetData(dbConn, cmd);
        return data.Read() ? ReadSchedule(data) : null;
    }

    // Returns the new id that the database created, or null if nothing was saved
    public virtual string? InsertSchedule(Schedule s)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
insert into schedule (tenant_id, chore_id, duedate, status)
values (@tenantid, @choreid, @duedate, @status)
returning schedule_id";
        // schedule_id is left out: the database creates it (see roomiefun.sql)
        AddScheduleParameters(cmd, s);
        return InsertDataReturningId(dbConn, cmd);
    }

    public virtual bool UpdateSchedule(Schedule s)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
update schedule set
    tenant_id = @tenantid,
    chore_id = @choreid,
    duedate = @duedate,
    status = @status
where schedule_id = @id";
        AddScheduleParameters(cmd, s);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, s.ScheduleId);
        return UpdateData(dbConn, cmd);
    }

    public virtual bool DeleteSchedule(string id)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "delete from schedule where schedule_id = @id";
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);
        return DeleteData(dbConn, cmd);
    }

    // Only changes the status of one chore, e.g. to "Completed"
    public virtual bool SetStatus(string id, string status)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = "update schedule set status = @status where schedule_id = @id";
        cmd.Parameters.AddWithValue("@status", NpgsqlDbType.Varchar, status);
        cmd.Parameters.AddWithValue("@id", NpgsqlDbType.Varchar, id);
        return UpdateData(dbConn, cmd);
    }

    // Insert and Update use the same parameters, so they are collected here.
    // The id is not included, because Insert does not send it (the database creates it).
    private static void AddScheduleParameters(NpgsqlCommand cmd, Schedule s)
    {
        // Npgsql does not accept C#'s null, so null must be sent as DBNull.Value
        cmd.Parameters.AddWithValue("@tenantid", NpgsqlDbType.Varchar, (object?)s.TenantId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@choreid", NpgsqlDbType.Varchar, (object?)s.ChoreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@duedate", NpgsqlDbType.Date, s.DueDate);
        cmd.Parameters.AddWithValue("@status", NpgsqlDbType.Varchar, s.Status);
    }

    private List<Schedule> ReadSchedules(NpgsqlConnection dbConn, NpgsqlCommand cmd)
    {
        var schedules = new List<Schedule>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            schedules.Add(ReadSchedule(data));
        }
        return schedules;
    }

    private static Schedule ReadSchedule(NpgsqlDataReader data)
    {
        return new Schedule
        {
            ScheduleId = (string)data["schedule_id"],
            TenantId = data["tenant_id"] as string,   // becomes null if the field is empty in the database
            ChoreId = data["chore_id"] as string,
            DueDate = DateOnly.FromDateTime((DateTime)data["duedate"]),
            Status = data["status"] as string ?? ""
        };
    }
}

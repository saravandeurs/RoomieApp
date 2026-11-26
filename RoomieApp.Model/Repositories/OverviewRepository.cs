using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using RoomieApp.Model.Entities;

namespace RoomieApp.Model.Repositories;

public class OverviewRepository : BaseRepository
{
    public OverviewRepository(IConfiguration configuration) : base(configuration) { }

    // All chores with the roommate's and chore's names. Can be filtered by status (e.g. "Pending").
    public virtual List<ChoreAssignment> GetAssignments(string? status)
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();

        // "left join" so chores still show even if the roommate or chore was deleted (null)
        cmd.CommandText = @"
select s.schedule_id,
       t.name        as tenant_name,
       c.description as chore_description,
       c.room_name,
       c.frequency,
       s.duedate,
       s.status
from schedule s
left join tenant t on s.tenant_id = t.tenant_id
left join chore  c on s.chore_id  = c.chore_id";

        if (!string.IsNullOrEmpty(status))
        {
            cmd.CommandText += " where s.status = @status";
            cmd.Parameters.AddWithValue("@status", NpgsqlDbType.Varchar, status);
        }
        cmd.CommandText += " order by s.duedate";

        var assignments = new List<ChoreAssignment>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            assignments.Add(new ChoreAssignment
            {
                ScheduleId = (string)data["schedule_id"],
                TenantName = data["tenant_name"] as string ?? "(none)",
                ChoreDescription = data["chore_description"] as string ?? "(none)",
                RoomName = data["room_name"] as string ?? "",
                Frequency = data["frequency"] as string ?? "",
                DueDate = DateOnly.FromDateTime((DateTime)data["duedate"]),
                Status = data["status"] as string ?? ""
            });
        }
        return assignments;
    }

    // Counts chores per roommate, sorted so the most active one is at the top
    public virtual List<TenantSummary> GetSummary()
    {
        using var dbConn = new NpgsqlConnection(ConnectionString);
        var cmd = dbConn.CreateCommand();
        cmd.CommandText = @"
select t.tenant_id,
       t.name,
       count(*) filter (where s.status = 'Completed') as completed,
       count(*) filter (where s.status = 'Pending')   as pending,
       count(*) filter (where s.status = 'Overdue')   as overdue
from tenant t
left join schedule s on s.tenant_id = t.tenant_id
group by t.tenant_id, t.name
order by completed desc, t.name";

        var summary = new List<TenantSummary>();
        using var data = GetData(dbConn, cmd);
        while (data.Read())
        {
            summary.Add(new TenantSummary
            {
                TenantId = (string)data["tenant_id"],
                Name = data["name"] as string ?? "",
                Completed = Convert.ToInt32(data["completed"]),
                Pending = Convert.ToInt32(data["pending"]),
                Overdue = Convert.ToInt32(data["overdue"])
            });
        }
        return summary;
    }
}

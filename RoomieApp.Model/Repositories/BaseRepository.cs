using Microsoft.Extensions.Configuration;
using Npgsql;

namespace RoomieApp.Model.Repositories;

public class BaseRepository
{
    protected string ConnectionString { get; }

    public BaseRepository(IConfiguration configuration)
    {
        ConnectionString = configuration.GetConnectionString("RoomieDb")
            ?? throw new InvalidOperationException("Connection string 'RoomieDb' mangler i appsettings.json.");
    }

    protected NpgsqlDataReader GetData(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteReader();
    }

    // The three methods below return true if at least one row was changed.
    // So the controller can answer "404 Not Found" if the id did not exist.
    protected bool InsertData(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    // Used when the database creates the id itself: the insert ends with "returning <id column>",
    // so we get the new id back (or null if nothing was inserted)
    protected string? InsertDataReturningId(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteScalar() as string;
    }

    protected bool UpdateData(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    protected bool DeleteData(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}

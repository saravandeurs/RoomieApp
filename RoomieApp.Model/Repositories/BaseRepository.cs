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

    // De tre metoder herunder returnerer true, hvis mindst én række blev ændret.
    // Så kan controlleren svare "404 Not Found", hvis id'et ikke fandtes.
    protected bool InsertData(NpgsqlConnection conn, NpgsqlCommand cmd)
    {
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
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

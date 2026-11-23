#nullable disable
using RoomieApp.Model.Entities;
using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using System;

namespace RoomieApp.Model.Repositories
{
    public class AuthRepository : BaseRepository
    {
        public AuthRepository(IConfiguration configuration) : base(configuration) { }

        public User ValidateUser(string username, string password)
        {
            NpgsqlConnection dbConn = null;
            try
            {
                dbConn = new NpgsqlConnection(ConnectionString);
                var cmd = dbConn.CreateCommand();
                cmd.CommandText = "SELECT * FROM users WHERE username = @username AND passwordhash = crypt(@password, passwordhash)";
                cmd.Parameters.AddWithValue("@username", NpgsqlDbType.Text, username);
                cmd.Parameters.AddWithValue("@password", NpgsqlDbType.Text, password);

                var data = GetData(dbConn, cmd);
                if (data != null && data.Read())
                {
                    return new User
                    {
                        Id = (int)data["id"],
                        Username = data["username"].ToString(),
                        PasswordHash = data["passwordhash"].ToString(),
                        Role = data["role"].ToString()
                    };
                }
                return null;
            }
            finally
            {
                dbConn?.Close();
            }
        }
    }
}

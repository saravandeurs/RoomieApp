// The course projects have Nullable turned off; this line does the same for this file
#nullable disable
namespace RoomieApp.Model.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; } // store hash, NOT raw password
        public string Role { get; set; } // "admin", "teacher", "student"
    }
}

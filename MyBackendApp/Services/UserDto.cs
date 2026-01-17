
namespace MyBackendApp.Services
{
    public class UserDto
    {
        public int Id { get;  set; }
        public string Name { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public string Status { get;  set; }
        public string[] Roles { get;  set; }
        public string Email { get;  set; }
    }
    public class User
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public IEnumerable<string> Roles { get; set; } = new List<string>();

        // NEW: Permissions array instead of single permission
        public IEnumerable<string> Permissions { get; set; } = new List<string>();

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }


}

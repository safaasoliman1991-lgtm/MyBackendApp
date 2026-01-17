// DummyDataService.cs - In-Memory Test Data
using System.Security.Cryptography;
using System.Text;

namespace MyBackendApp.Services
{
    public class DummyDataService
    {
        //  Test users with different roles
        public static List<TestUser> GetTestUsers()
        {
            return new List<TestUser>
            {
                // 1. ADMIN USER - Full Access
                new TestUser
                {
                    Id = "1",
                    Username = "admin",
                    Password = "Admin@123", // Must match your validation
                    Email = "admin@test.com",
                    Name = "Admin User",
                    Roles = new[] { "Admin", "Manager" },
                    Status = "Active"
                },

                // 2. MANAGER USER - Moderate Access
                new TestUser
                {
                    Id = "2",
                    Username = "manager",
                    Password = "Manager@123",
                    Email = "manager@test.com",
                    Name = "Manager User",
                    Roles = new[] { "Manager", "User" },
                    Status = "Active"
                },

                // 3. REGULAR USER - Limited Access
                new TestUser
                {
                    Id = "3",
                    Username = "user",
                    Password = "User@123",
                    Email = "user@test.com",
                    Name = "Regular User",
                    Roles = new[] { "User" },
                    Status = "Active"
                },

                // 4. GUEST USER - View Only
                new TestUser
                {
                    Id = "4",
                    Username = "guest",
                    Password = "Guest@123",
                    Email = "guest@test.com",
                    Name = "Guest User",
                    Roles = new[] { "Guest" },
                    Status = "Active"
                },

                // 5. INACTIVE USER - Should not be able to login
                new TestUser
                {
                    Id = "5",
                    Username = "inactive",
                    Password = "Inactive@123",
                    Email = "inactive@test.com",
                    Name = "Inactive User",
                    Roles = new[] { "User" },
                    Status = "Inactive"
                },

                // 6. MULTI-ROLE USER - Admin + Manager + User
                new TestUser
                {
                    Id = "6",
                    Username = "superadmin",
                    Password = "Super@123",
                    Email = "superadmin@test.com",
                    Name = "Super Admin",
                    Roles = new[] { "Admin", "Manager", "User" },
                    Status = "Active"
                },

                // 7. USER WITH NO ROLES - Edge case
                new TestUser
                {
                    Id = "7",
                    Username = "norole",
                    Password = "NoRole@123",
                    Email = "norole@test.com",
                    Name = "No Role User",
                    Roles = Array.Empty<string>(),
                    Status = "Active"
                }
            };
        }

        //  Test users list for Users API
        public static List<UserDto> GetDummyUsers()
        {
            return new List<UserDto>
            {
                new UserDto { Id = 1, Name = "John Admin", Email = "john@test.com", Roles = new[] { "Admin" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddMonths(-6) },
                new UserDto { Id = 2, Name = "Sarah Manager", Email = "sarah@test.com", Roles = new[] { "Manager", "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddMonths(-5) },
                new UserDto { Id = 3, Name = "Mike User", Email = "mike@test.com", Roles = new[] { "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddMonths(-4) },
                new UserDto { Id = 4, Name = "Lisa Guest", Email = "lisa@test.com", Roles = new[] { "Guest" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddMonths(-3) },
                new UserDto { Id = 5, Name = "Tom Admin", Email = "tom@test.com", Roles = new[] { "Admin", "Manager" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddMonths(-2) },
                new UserDto { Id = 6, Name = "Emma User", Email = "emma@test.com", Roles = new[] { "User" }, Status = "Inactive", CreatedAt = DateTime.UtcNow.AddMonths(-1) },
                new UserDto { Id = 7, Name = "David Manager", Email = "david@test.com", Roles = new[] { "Manager" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-30) },
                new UserDto { Id = 8, Name = "Anna Admin", Email = "anna@test.com", Roles = new[] { "Admin" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-25) },
                new UserDto { Id = 9, Name = "Chris User", Email = "chris@test.com", Roles = new[] { "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-20) },
                new UserDto { Id = 10, Name = "Sophie Guest", Email = "sophie@test.com", Roles = new[] { "Guest" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-15) },
                new UserDto { Id = 11, Name = "James Manager", Email = "james@test.com", Roles = new[] { "Manager", "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-10) },
                new UserDto { Id = 12, Name = "Olivia User", Email = "olivia@test.com", Roles = new[] { "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-5) },
                new UserDto { Id = 13, Name = "Robert Admin", Email = "robert@test.com", Roles = new[] { "Admin", "User" }, Status = "Active", CreatedAt = DateTime.UtcNow.AddDays(-3) },
                new UserDto { Id = 14, Name = "Grace Guest", Email = "grace@test.com", Roles = new[] { "Guest" }, Status = "Inactive", CreatedAt = DateTime.UtcNow.AddDays(-1) },
                new UserDto { Id = 15, Name = "Daniel User", Email = "daniel@test.com", Roles = new[] { "User" }, Status = "Active", CreatedAt = DateTime.UtcNow },
            };
        }

        //  Applications with role requirements
        public static List<AppCardDto> GetApplications()
        {
            return new List<AppCardDto>
            {
                new AppCardDto
                {
                    Id = 1,
                    Name = "premarital",
                    Route = "/premarital",
                    RequiredRoles = new[] { "Admin", "Manager" },
                    Description = "Premarital Application Management"
                },
                new AppCardDto
                {
                    Id = 2,
                    Name = "clinicalattachment",
                    Route = "/clinicalattachment",
                    RequiredRoles = new[] { "Admin", "User" },
                    Description = "Clinical Attachment System"
                },
                new AppCardDto
                {
                    Id = 3,
                    Name = "salesdashboard",
                    Route = "/sales-dashboard",
                    RequiredRoles = new[] { "Manager" },
                    Description = "Sales Analytics Dashboard"
                },
                new AppCardDto
                {
                    Id = 4,
                    Name = "reporting",
                    Route = "/reporting",
                    RequiredRoles = new[] { "Admin", "Manager" },
                    Description = "Advanced Reporting Tools"
                },
                new AppCardDto
                {
                    Id = 5,
                    Name = "usermanagement",
                    Route = "/user-management",
                    RequiredRoles = new[] { "Admin" },
                    Description = "User Management System"
                },
                new AppCardDto
                {
                    Id = 6,
                    Name = "publicdashboard",
                    Route = "/public",
                    RequiredRoles = new[] { "Admin", "Manager", "User", "Guest" },
                    Description = "Public Dashboard"
                }
            };
        }
    }

    //  Test User Model
    public class TestUser
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string Status { get; set; } = "Active";
    }

    //  Application DTO with roles
    public class AppCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string[] RequiredRoles { get; set; } = Array.Empty<string>();
        public string Description { get; set; } = string.Empty;
    }
}
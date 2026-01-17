using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Routing;
using MyBackendApp.Models;
using System.Reflection.Emit;
using System.Security;
using System.Security.Cryptography;

namespace MyBackendApp.Services
{
    public interface IUserService
    {
        Task<User?> ValidateCredentialsAsync(string username, string password);
        Task<User?> GetByIdAsync(string userId);
        Task<User?> GetByUsernameAsync(string username);
    }

    public class UserService : IUserService
    {
        private readonly List<User> _users;

        public UserService()
        {
            // Initialize with dummy users
            _users = new List<User>
            {
                new User
                {
                    Id = "1",
                    Username = "admin",
                    // Password: Admin@123
                    PasswordHash = HashPassword("Admin@123"),
                    Roles = new[] { "Admin", "User" },
                    // Admin has ALL permissions
                    Permissions = new[]
                    {
                        "view_premarital",
                        "edit_premarital",
                        "delete_premarital",
                        "view_clinical_attachment",
                        "edit_clinical_attachment",
                        "delete_clinical_attachment",
                        "view_user",
                        "create_user",
                        "view_patientservices",
                        "delete_user",
                        "view_clinical_reports",
                        "edit_settings",
                        "edit_clinicalattachment_settings",

                         "view_medicalservices_sickleave",
                         "view_medicalservices_medicalreport",
                         "view_medicalservices_Vaccines",
                         "view_personalinformation_dashboard",
                         "view_personalinformation_healthcard",
                         "view_clinicalattachment_reports"
      },
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    IsActive = true
                },
                new User
                {
                    Id = "2",
                    Username = "john.doe",
                    // Password: User@1234
                    PasswordHash = HashPassword("User@1234"),
                    Roles = new[] { "User" },
                    // Regular user - limited permissions
                    Permissions = new[]
                    {
                        "view_clinical_attachment",
                        "view_clinicalattachment_applications",
                        "view_clinicalattachment_dashboard",
                        "edit_user",
                        //"view_users",
                        //"edit_users",
                        //"delete_users",
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    IsActive = true
                },
                new User
                {
                    Id = "3",
                    Username = "jane.smith",
                    // Password: Manager@123
                    PasswordHash = HashPassword("Manager@123"),
                    Roles = new[] { "Manager", "User" },
                    // Manager - more permissions
                    Permissions = new[]
                    {
                        "view_premarital",
                        "edit_premarital",
                        "view_clinical_attachment",
                        "edit_clinical_attachment",
                        "view_users",
                        "view_reports"
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    IsActive = true
                },
                new User
                {
                    Id = "4",
                    Username = "testuser",
                    // Password: Test@12345
                    PasswordHash = HashPassword("Test@12345"),
                    Roles = new[] { "User" },
                    // Test user - specific permissions
                    Permissions = new[]
                    {
                        "view_clinical_attachment"
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    IsActive = true
                },
                new User
                {
                    Id = "5",
                    Username = "disabled",
                    // Password: Disabled@1
                    PasswordHash = HashPassword("Disabled@1"),
                    Roles = new[] { "User" },
                    Permissions = new string[] { },
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    IsActive = false // Inactive user
                },
                new User
                {
                    Id = "6",
                    Username = "Finance",
                    // Password: Finance@6
                    PasswordHash = HashPassword("Finance@6"),
                    Roles = new[] { "Finance" },
                    // Finance user - finance-related permissions
                    Permissions = new[]
                    {
                        "view_financial_dashboard",
                        "edit_financial_reports",
                        "view_reports"
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    IsActive = true
                },
                new User
                {
                    Id = "7",
                    Username = "premarital.user",
                    // Password: Premarital@7
                    PasswordHash = HashPassword("Premarital@7"),
                    Roles = new[] { "User" },
                    // User with ONLY premarital permissions
                    Permissions = new[]
                    {
                        "view_premarital",
                        "edit_premarital",
                        "view_premarital_dashboard",
                        "view_premarital_applications",
                        "view_premarital_reports",
                        "edit_premarital_settings"
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    IsActive = true
                }
            };
        }

        public Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null || !user.IsActive)
            {
                return Task.FromResult<User?>(null);
            }

            // Verify password
            if (!VerifyPassword(password, user.PasswordHash))
            {
                return Task.FromResult<User?>(null);
            }

            return Task.FromResult<User?>(user);
        }

        public Task<User?> GetByIdAsync(string userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId && u.IsActive);
            return Task.FromResult(user);
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.IsActive);
            return Task.FromResult(user);
        }

        // Password hashing using PBKDF2
        private static string HashPassword(string password)
        {
            // Generate a random salt
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);

            // Hash password with salt
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8));

            // Combine salt and hash for storage (salt:hash)
            return $"{Convert.ToBase64String(salt)}:{hashed}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                // Split stored hash into salt and hash
                var parts = storedHash.Split(':');
                if (parts.Length != 2)
                {
                    return false;
                }

                var salt = Convert.FromBase64String(parts[0]);
                var hash = parts[1];

                // Hash the provided password with the stored salt
                string computedHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 100000,
                    numBytesRequested: 256 / 8));

                // Compare hashes
                return hash == computedHash;
            }
            catch
            {
                return false;
            }
        }
    }
}
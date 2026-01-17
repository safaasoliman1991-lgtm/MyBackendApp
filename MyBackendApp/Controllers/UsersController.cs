using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBackendApp.Services;

namespace MyBackendApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? role = null)
        {
            // Validate pagination
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            // Get dummy users
            var allUsers = DummyDataService.GetDummyUsers();

            // Apply filters
            var filtered = allUsers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                filtered = filtered.Where(u =>
                    (u.Name != null && u.Name.ToLower().Contains(searchLower)) ||
                    u.Email.ToLower().Contains(searchLower)
                ).AsQueryable();
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                filtered = filtered.Where(u =>
                    u.Roles.Any(r => r.Equals(role, StringComparison.OrdinalIgnoreCase))
                ).AsQueryable();
            }

            var total = filtered.Count();

            // Apply pagination
            var data = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                data,
                total,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)total / pageSize)
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = DummyDataService.GetDummyUsers()
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }
        //[HttpPost]
        //[RequireCrudPermission("user", CrudOperation.Create)]
        //public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        //{
        //    // Backend validates permission here
        //    // Frontend permission is just for UX
        //    var user = await _userService.CreateUserAsync(dto);
        //    return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        //}
        // Admin only endpoints
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateUser([FromBody] CreateUserRequest request)
        {
            // Simulate creation
            var newUser = new UserDto
            {
                Id = 100, // Mock ID
                Name = request.Name,
                Email = request.Email,
                Roles = request.Roles,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            var user = DummyDataService.GetDummyUsers()
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            // Simulate update
            if (request.Name != null) user.Name = request.Name;
            if (request.Email != null) user.Email = request.Email;
            if (request.Roles != null) user.Roles = request.Roles;

            return Ok(user);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteUser(int id)
        {
            var user = DummyDataService.GetDummyUsers()
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateUserStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var user = DummyDataService.GetDummyUsers()
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.Status = request.Status;
            return Ok(user);
        }
    }

    public class CreateUserRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
    }

    public class UpdateUserRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string[]? Roles { get; set; }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; } = "Active";
    }
}
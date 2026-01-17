using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MyBackendApp.Controllers
{
    public class AppCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string color { get; set; } = "bg-info";
        public string[] RequiredRoles { get; set; } = Array.Empty<string>();
    }

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationsController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetApplications()
        {
            //Get user roles from verified JWT claims
            var userRoles = User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToHashSet(); // Use HashSet for O(1) lookup

            if (!userRoles.Any())
            {
                return Ok(Array.Empty<AppCardDto>());
            }

            //Get applications from database (with caching)
            var allApplications = await _applicationService.GetAllApplicationsAsync();

            //Filter based on user roles
            var allowedApplications = allApplications
                .Where(app => app.RequiredRoles.Any(role => userRoles.Contains(role)))
                .Select(app => new AppCardDto
                {
                    Id = app.Id,
                    Name = app.Name,
                    Route = app.Route,
                    color = app.color,
                    RequiredRoles = app.RequiredRoles // Include for frontend checks
                })
                .ToList();

            return Ok(allowedApplications);
        }

        //Endpoint to check specific permission
        [HttpGet("check-permission/{permission}")]
        public IActionResult CheckPermission(string permission)
        {
            var hasPermission = User.HasClaim(c =>
                c.Type == "Permission" && c.Value == permission);

            return Ok(new { hasPermission });
        }
    }

    //Interface for application service
    public interface IApplicationService
    {
        Task<IEnumerable<Application>> GetAllApplicationsAsync();
    }

    //Domain model
    public class Application
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string[] RequiredRoles { get; set; } = Array.Empty<string>();
        public bool IsActive { get; set; } = true;
        public string color { get; set; } = "bg-info";
    }
}
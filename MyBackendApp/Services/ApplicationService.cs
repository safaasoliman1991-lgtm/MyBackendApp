using MyBackendApp.Controllers;

namespace MyBackendApp.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly List<Application> _applications;
    //        { name: 'app1', cardstyle: '', color: 'bg-danger' },
    //{ name: 'app2', cardstyle: '', color: 'bg-secondary' },
    //{ name: 'app3', cardstyle: '', color: 'bg-success' },
    //{ name: 'app4', cardstyle: '', color: 'bg-warning' },
    //{ name: 'app5', cardstyle: '', color: 'bg-info' },
    //{ name: 'app6', cardstyle: '', color: 'bg-primary' },
        public ApplicationService()
        {
            // Initialize with dummy applications
            _applications = new List<Application>
            {
                // Admin-only applications
                new Application
                {
                    Id = 1,
                    Name = "User Management",
                    Route = "/admin/users",
                    RequiredRoles = new[] { "Admin" },
                    IsActive = true,
                    color="bg-danger"
                },
                new Application
                {
                    Id = 2,
                    Name = "patientservices",
                    Route = "/patientservices",
                    RequiredRoles = new[] { "Admin" },
                    IsActive = true,
                    color="bg-secondary"
                },
                new Application
                {
                    Id = 3,
                    Name = "clinicalattachment",
                    Route = "/applications/clinicalattachment",
                    RequiredRoles = new[] { "Admin","User" },
                    IsActive = true,
                    color="bg-success"
                },
                new Application
                {
                    Id = 4,
                    Name = "Security Dashboard",
                    Route = "/admin/security",
                    RequiredRoles = new[] { "Admin" },
                    IsActive = true,
                    color="bg-warning"
                },

                // Manager applications
                new Application
                {
                    Id = 5,
                    Name = "Team Dashboard",
                    Route = "/manager/team",
                    RequiredRoles = new[] { "Manager", "Admin" },
                    IsActive = true,
                    color="bg-info"
                },
                new Application
                {
                    Id = 6,
                    Name = "Reports & Analytics",
                    Route = "/manager/reports",
                    RequiredRoles = new[] { "Manager", "Admin" },
                    IsActive = true,
                    color="bg-primary"
                },
                new Application
                {
                    Id = 7,
                    Name = "Project Management",
                    Route = "/manager/projects",
                    RequiredRoles = new[] { "Manager", "Admin" },
                    IsActive = true,
                    color="bg-teal"
                },
                new Application
                {
                    Id = 8,
                    Name = "Performance Reviews",
                    Route = "/manager/reviews",
                    RequiredRoles = new[] { "Manager", "Admin" },
                    IsActive = true,
                    color="bg-pink"
                },

                // User applications (available to all authenticated users)
                new Application
                {
                    Id = 9,
                    Name = "My Profile",
                    Route = "/user/profile",
                    RequiredRoles = new[] { "User", "Manager", "Admin" },
                    IsActive = true,
                    color="bg-coral"
                },
                new Application
                {
                    Id = 10,
                    Name = "Dashboard",
                    Route = "/user/dashboard",
                    RequiredRoles = new[] { "User", "Manager", "Admin" },
                    IsActive = true,
                    color="bg-mint"
                },
                new Application
                {
                    Id = 11,
                    Name = "My Tasks",
                    Route = "/user/tasks",
                    RequiredRoles = new[] { "User", "Manager", "Admin" },
                    IsActive = true,
                    color="bg-navy"
                },
                new Application
                {
                    Id = 12,
                    Name = "Documents",
                    Route = "/user/documents",
                    RequiredRoles = new[] { "User", "Manager", "Admin" },
                    IsActive = true,
                    color="bg-darkred"
                },
                //new Application
                //{
                //    Id = 13,
                //    Name = "Messages",
                //    Route = "/user/messages",
                //    RequiredRoles = new[] { "User", "Manager", "Admin" },
                //    IsActive = true,
                //    color=""
                //},
                
                //new Application
                //{
                //    Id = 14,
                //    Name = "Calendar",
                //    Route = "/user/calendar",
                //    RequiredRoles = new[] { "User", "Manager", "Admin" },
                //    IsActive = true,
                //    color=""
                //},
                //// Special applications with multiple role requirements
                //new Application
                //{
                //    Id = 15,
                //    Name = "Financial Dashboard",
                //    Route = "/finance/dashboard",
                //    RequiredRoles = new[] { "Finance", "Admin" },
                //    IsActive = true
                //},
                //new Application
                //{
                //    Id = 16,
                //    Name = "HR Portal",
                //    Route = "/hr/portal",
                //    RequiredRoles = new[] { "HR", "Admin" },
                //    IsActive = true
                //},
                //new Application
                //{
                //    Id = 17,
                //    Name = "Support Tickets",
                //    Route = "/support/tickets",
                //    RequiredRoles = new[] { "Support", "Manager", "Admin" },
                //    IsActive = true
                //},

                //// Inactive application (for testing)
                //new Application
                //{
                //    Id = 18,
                //    Name = "Legacy System",
                //    Route = "/legacy/system",
                //    RequiredRoles = new[] { "Admin" },
                //    IsActive = false // Will be filtered out
                //},

                //// Public/guest applications
                //new Application
                //{
                //    Id = 19,
                //    Name = "Help Center",
                //    Route = "/help",
                //    RequiredRoles = new[] { "User", "Manager", "Admin", "Guest" },
                //    IsActive = true
                //},
                //new Application
                //{
                //    Id = 20,
                //    Name = "Company News",
                //    Route = "/news",
                //    RequiredRoles = new[] { "User", "Manager", "Admin" },
                //    IsActive = true
                //}
            };
        }

        public Task<IEnumerable<Application>> GetAllApplicationsAsync()
        {
            // Filter to return only active applications
            var activeApplications = _applications.Where(app => app.IsActive);
            return Task.FromResult(activeApplications);
        }

        // Additional helper methods for management (optional)
        public Task<Application?> GetApplicationByIdAsync(int id)
        {
            var application = _applications.FirstOrDefault(app => app.Id == id);
            return Task.FromResult(application);
        }

        public Task<IEnumerable<Application>> GetApplicationsByRoleAsync(string role)
        {
            var applications = _applications
                .Where(app => app.IsActive && app.RequiredRoles.Contains(role));
            return Task.FromResult(applications);
        }
    }
}
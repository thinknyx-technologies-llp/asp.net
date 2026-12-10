using Microsoft.AspNetCore.Identity;

namespace TaskManagementSystem.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Project> CreatedProjects { get; set; }
        = new List<Project>();

    public ICollection<ProjectTask> AssignedTasks { get; set; }
        = new List<ProjectTask>();
}
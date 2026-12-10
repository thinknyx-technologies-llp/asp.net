using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string CreatedById { get; set; } = string.Empty;

    public ApplicationUser? CreatedBy { get; set; }

    public ICollection<ProjectTask> Tasks { get; set; }
        = new List<ProjectTask>();
}
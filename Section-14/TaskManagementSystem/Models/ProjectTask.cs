using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models;

public class ProjectTask
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "Pending";

    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    public string AssignedToId { get; set; } = string.Empty;

    public ApplicationUser? AssignedTo { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Data.Entities;

public class TaskItem
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    

    public bool IsCompleted { get; set; }

    public bool IsDeleted { get; set; }


    public DateTime CreatedAt { get; set; }

    public DateTime DeletedAt { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Data.Entities;

public class TaskItem
{
    [Key]
    public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Задайте заголовок задачи")]
    [MaxLength(length:100, ErrorMessage = "Слишком длинный заголовок")]
    public string Title { get; set; } = string.Empty;
    

    public bool IsCompleted { get; set; }

    public bool IsDeleted { get; set; }


    public DateTime CreatedAt { get; set; }

    public DateTime DeletedAt { get; set; }
}
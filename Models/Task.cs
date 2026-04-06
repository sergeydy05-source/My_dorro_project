using System.Net.Mail;
using System.Xml.Linq;

namespace My_dorro_project.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int TaskPriority { get; set; } // enum: Low, Medium, High, Critical
        public TaskStatus Status { get; set; } // enum: New, InProgress, Review, Done, Cancelled
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Внешние ключи
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
        public int CreatedById { get; set; }
        public int? ParentTaskId { get; set; } // для подзадач

        // Навигационные свойства
        public Project Project { get; set; }
        public User? AssignedTo { get; set; }
        public User CreatedBy { get; set; }
        public Task? ParentTask { get; set; }
        public ICollection<Task> SubTasks { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<Attachment> Attachments { get; set; }
        public ICollection<Tag> Tags { get; set; }
    }
}

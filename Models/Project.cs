namespace My_dorro_project.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; } // enum: Active, Archived, Completed
        public DateTime CreatedAt { get; set; }
        public DateTime? Deadline { get; set; }
        public int OwnerId { get; set; }

        // Навигационные свойства
        public User Owner { get; set; }
        public ICollection<Task> Tasks { get; set; }
        public ICollection<ProjectMember> Members { get; set; }
    }
}

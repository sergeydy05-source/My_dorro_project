namespace My_dorro_project.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? FullName { get; set; }
        public int UserRole { get; set; } // enum: User, Manager, Admin
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        // Навигационные свойства
        public ICollection<Task> AssignedTasks { get; set; }
        public ICollection<Task> CreatedTasks { get; set; }
        public ICollection<Project> OwnedProjects { get; set; }
    }
}

namespace My_dorro_project.Models
{
    public class TaskHistory
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string ChangedField { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime ChangedAt { get; set; }
        public int ChangedByUserId { get; set; }

        public Task Task { get; set; }
        public User ChangedBy { get; set; }
    }
}

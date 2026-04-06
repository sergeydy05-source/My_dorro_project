namespace My_dorro_project.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int TaskId { get; set; }
        public int AuthorId { get; set; }

        public Task Task { get; set; }
        public User Author { get; set; }
    }
}


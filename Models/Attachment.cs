namespace My_dorro_project.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }

        public int TaskId { get; set; }
        public int UploadedById { get; set; }

        public Task Task { get; set; }
        public User UploadedBy { get; set; }
    }
}

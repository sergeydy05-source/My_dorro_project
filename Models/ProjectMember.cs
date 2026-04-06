namespace My_dorro_project.Models
{
    public class ProjectMember
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public int MemberRole { get; set; } // enum: Viewer, Contributor, Manager

        public Project Project { get; set; }
        public User User { get; set; }
    }
}

namespace My_dorro_project.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; } // HEX-код для отображения

        public ICollection<Task> Tasks { get; set; }
    }
}

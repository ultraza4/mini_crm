namespace MiniCrm.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public DateTime DueDate { get; set; }
    public int ProgressPercentage { get; set; }

    public Employee? Employee { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

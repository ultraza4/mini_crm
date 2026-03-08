namespace MiniCrm.Api.Models;

public class Comment
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }

    public TaskItem? TaskItem { get; set; }
}

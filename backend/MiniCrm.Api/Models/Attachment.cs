namespace MiniCrm.Api.Models;

public class Attachment
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;

    public TaskItem? TaskItem { get; set; }
}

using MiniCrm.Api.Models;

namespace MiniCrm.Api.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetTasksAsync(int? employeeId);
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task UpdateTaskAsync(TaskItem task);
    Task DeleteTaskAsync(TaskItem task);
    Task<Comment> AddCommentAsync(Comment comment);
    Task<Attachment> AddAttachmentAsync(Attachment attachment);
}

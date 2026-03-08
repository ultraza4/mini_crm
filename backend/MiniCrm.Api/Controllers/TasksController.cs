using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Models;
using MiniCrm.Api.Repositories;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IWebHostEnvironment _env;

    public TasksController(ITaskRepository taskRepository, IWebHostEnvironment env)
    {
        _taskRepository = taskRepository;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] int? employeeId)
    {
        var tasks = await _taskRepository.GetTasksAsync(employeeId);
        return Ok(tasks);
    }

    [HttpGet("reports/overdue")]
    public async Task<IActionResult> GetOverdueTasks()
    {
        var tasks = await _taskRepository.GetOverdueTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] TaskItem task)
    {
        task.CreateDate = DateTime.Now;
        var created = await _taskRepository.CreateTaskAsync(task);
        return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskItem taskUpdate)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        task.Title = taskUpdate.Title;
        task.Description = taskUpdate.Description;
        task.DueDate = taskUpdate.DueDate;
        task.ProgressPercentage = taskUpdate.ProgressPercentage;

        await _taskRepository.UpdateTaskAsync(task);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        await _taskRepository.DeleteTaskAsync(task);
        return NoContent();
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, [FromBody] Comment comment)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        comment.TaskItemId = id;
        comment.CreateDate = DateTime.Now;
        var addedComment = await _taskRepository.AddCommentAsync(comment);

        return Ok(addedComment);
    }

    [HttpPost("{id}/files")]
    public async Task<IActionResult> UploadFile(int id, IFormFile file)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        var uploadsPath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new Attachment
        {
            TaskItemId = id,
            FileName = file.FileName,
            FilePath = $"/uploads/{uniqueFileName}"
        };

        var addedAttachment = await _taskRepository.AddAttachmentAsync(attachment);

        return Ok(addedAttachment);
    }
}

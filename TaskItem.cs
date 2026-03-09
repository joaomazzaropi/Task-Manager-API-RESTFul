using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Entidade de domínio — regras de negócio ficam AQUI, não na APLICAÇÃO.
/// </summary>
public sealed class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? DueDate { get; private set; }

    private TaskItem() { } // EF Core

    // Factory method — garante que nenhuma Task "spawne" em um local errado
    public static TaskItem Create(string title, string? description, Priority priority, DateTime? dueDate = null)
    {
        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Status = TaskItemStatus.Pending,
            Priority = priority,
            DueDate = dueDate,
            CreatedAt = DateTime.UtcNow
        };
    }

    public Result Complete()
    {
        if (Status == TaskItemStatus.Completed)
            return Result.Failure("A tarefa já está concluída.");

        if (Status == TaskItemStatus.Cancelled)
            return Result.Failure("Não é possível concluir uma tarefa cancelada.");

        Status = TaskItemStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status == TaskItemStatus.Completed)
            return Result.Failure("Não é possível cancelar uma tarefa já concluída.");

        if (Status == TaskItemStatus.Cancelled)
            return Result.Failure("A tarefa já está cancelada.");

        Status = TaskItemStatus.Cancelled;
        return Result.Success();
    }

    public Result Update(string title, string? description, Priority priority, DateTime? dueDate)
    {
        if (Status is TaskItemStatus.Completed or TaskItemStatus.Cancelled)
            return Result.Failure("Não é possível editar uma tarefa finalizada.");

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        return Result.Success();
    }

    public bool IsOverdue() =>
        DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status == TaskItemStatus.Pending;
}

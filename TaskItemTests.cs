using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using Xunit;

namespace TaskManager.Tests.Tasks;

public sealed class TaskItemTests
{
    [Fact]
    public void Create_ValidData_ShouldReturnPendingTask()
    {
        // Act
        var task = TaskItem.Create("Minha tarefa", "Descrição", Priority.Medium);

        // Assert
        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("Minha tarefa", task.Title);
        Assert.Equal(TaskItemStatus.Pending, task.Status);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void Complete_PendingTask_ShouldSucceed()
    {
        // Arrange
        var task = TaskItem.Create("Tarefa", null, Priority.Low);

        // Act
        var result = task.Complete();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(TaskItemStatus.Completed, task.Status);
        Assert.NotNull(task.CompletedAt);
    }

    [Fact]
    public void Complete_AlreadyCompleted_ShouldFail()
    {
        // Arrange
        var task = TaskItem.Create("Tarefa", null, Priority.Low);
        task.Complete();

        // Act
        var result = task.Complete();

        // Assert
        Assert.True(result.IsFailure);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void Cancel_CompletedTask_ShouldFail()
    {
        // Arrange
        var task = TaskItem.Create("Tarefa", null, Priority.Low);
        task.Complete();

        // Act
        var result = task.Cancel();

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void IsOverdue_PastDueDate_ShouldReturnTrue()
    {
        // Arrange
        var task = TaskItem.Create("Tarefa atrasada", null, Priority.High, DateTime.UtcNow.AddDays(-1));

        // Assert
        Assert.True(task.IsOverdue());
    }

    [Fact]
    public void Update_CompletedTask_ShouldFail()
    {
        // Arrange
        var task = TaskItem.Create("Tarefa", null, Priority.Low);
        task.Complete();

        // Act
        var result = task.Update("Novo título", null, Priority.High, null);

        // Assert
        Assert.True(result.IsFailure);
    }
}

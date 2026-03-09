using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Tasks.Commands.CompleteTask;
using TaskManager.Application.Tasks.Commands.CreateTask;
using TaskManager.Application.Tasks.Commands.UpdateTask;
using TaskManager.Application.Tasks.Queries.GetAllTasks;
using TaskManager.Application.Tasks.Queries.GetTaskById;
using TaskManager.Domain.Enums;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Lista todas as tarefas, com filtro opcional por status.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] TaskItemStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllTasksQuery(status), cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>Retorna uma tarefa pelo Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(new { result.Error });
    }

    /// <summary>Cria uma nova tarefa.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : BadRequest(new { result.Error });
    }

    /// <summary>Atualiza título, descrição, prioridade e prazo.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskCommand(id, request.Title, request.Description, request.Priority, request.DueDate);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error!.Contains("não encontrada") ? NotFound(new { result.Error }) : BadRequest(new { result.Error });

        return Ok(result.Value);
    }

    /// <summary>Marca a tarefa como concluída.</summary>
    [HttpPatch("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CompleteTaskCommand(id), cancellationToken);

        if (result.IsFailure)
            return result.Error!.Contains("não encontrada") ? NotFound(new { result.Error }) : BadRequest(new { result.Error });

        return Ok(result.Value);
    }
}

// Request DTO separado para não expor o Command diretamente na rota com Id
public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    Priority Priority,
    DateTime? DueDate
);

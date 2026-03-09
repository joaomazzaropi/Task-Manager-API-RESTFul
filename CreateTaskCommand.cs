using FluentValidation;
using MediatR;
using TaskManager.Application.Common.DTOs;
using TaskManager.Application.Common.Mappings;
using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Tasks.Commands.CreateTask;

// ── Command ─────────────────────────────────────────────────────────────────
// Records
public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    Priority Priority,
    DateTime? DueDate
) : IRequest<Result<TaskDto>>;

// ── Handler ──────────────────────────────────────────────────────────────────
public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<TaskDto>>
{
    private readonly ITaskRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(ITaskRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate
        );

        await _repository.AddAsync(task, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success(task.ToDto());
    }
}

// ── Validator ─────────────────────────────────────────────────────────────────
// FluentValidation
public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(200).WithMessage("O título deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("A descrição deve ter no máximo 1000 caracteres.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Prioridade inválida.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("A data de vencimento deve ser futura.")
            .When(x => x.DueDate.HasValue);
    }
}

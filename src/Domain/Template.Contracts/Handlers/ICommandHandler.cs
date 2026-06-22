namespace Template.Contracts.Handlers;

public interface ICommandHandler<TCommand>
{
    Task<Unit> Handle(TCommand command);
}

public interface ICommandHandler<TCommand, TResult>
{
    Task<TResult> Handle(TCommand command);
}

namespace Template.Contracts.Handlers;

public interface IQueryHandler<TQuery, TResult>
{
    Task<TResult?> Handle(TQuery query);
}

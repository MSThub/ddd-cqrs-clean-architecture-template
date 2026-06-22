using Template.Application.Records.Queries.GetRecordById;
using Template.Contracts.Persistence;

namespace Template.Application.Abstractions.Persistence.Records;

public interface IRecordQuery : IQuery
{
    Task<RecordDto?> GetByIdAsync(int id);
}
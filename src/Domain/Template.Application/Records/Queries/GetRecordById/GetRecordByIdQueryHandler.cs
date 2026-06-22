using MediatR;
using Template.Application.Abstractions.Persistence.Records;
using Template.Contracts.Handlers;

namespace Template.Application.Records.Queries.GetRecordById;

public class GetRecordByIdQueryHandler(IRecordQuery recordQuery) 
    : IRequestHandler<GetRecordByIdQuery, RecordDto?>
{
    public Task<RecordDto?> Handle(GetRecordByIdQuery request, CancellationToken cancellationToken)
    {
        return recordQuery.GetByIdAsync(request.Id);
    }
}
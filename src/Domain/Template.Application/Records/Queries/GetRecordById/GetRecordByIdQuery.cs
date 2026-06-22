using MediatR;

namespace Template.Application.Records.Queries.GetRecordById;

public class GetRecordByIdQuery : IRequest<RecordDto?>
{
    public int Id { get; set; }
}
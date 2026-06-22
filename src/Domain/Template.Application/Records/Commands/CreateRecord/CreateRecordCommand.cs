using MediatR;

namespace Template.Application.Records.Commands.CreateRecord;

public class CreateRecordCommand : IRequest
{
    public string Name { get; set; }
}
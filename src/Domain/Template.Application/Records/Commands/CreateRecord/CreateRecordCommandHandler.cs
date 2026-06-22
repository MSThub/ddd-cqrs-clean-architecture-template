using MediatR;
using Template.Contracts.Persistence;
using Template.Application.Abstractions.Persistence.Records;
using Unit = Template.Contracts.Handlers.Unit;

namespace Template.Application.Records.Commands.CreateRecord;

public class CreateRecordCommandHandler(
    IRecordRepository repository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRecordCommand>
{
    public Task Handle(CreateRecordCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
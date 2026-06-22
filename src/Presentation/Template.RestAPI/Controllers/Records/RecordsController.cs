using MediatR;
using Microsoft.AspNetCore.Mvc;
using Template.Application.Records.Commands.CreateRecord;
using Template.Application.Records.Queries.GetRecordById;
using Template.Contracts.Handlers;

namespace Template.RestAPI.Controllers.Records;

[ApiController]
[Route("api/v1/records")]
public class RecordsController(
    IMediator mediator,
    IQueryHandler<GetRecordByIdQuery, RecordDto> getRecordByIdQueryHandler) : ControllerBase
{
    [HttpPost]
    public async Task CreateRecord([FromBody] CreateRecordCommand command)
    {
        await mediator.Send(command);
    }

    [HttpGet("{id}")]
    public async Task<RecordDto?> GetRecordById([FromRoute] int id)
    {
        return await mediator.Send(new GetRecordByIdQuery
        {
            Id = id
        });
    }
}
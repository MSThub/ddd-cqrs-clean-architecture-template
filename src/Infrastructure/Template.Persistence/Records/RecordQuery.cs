using System.Data;
using Dapper;
using Template.Application.Abstractions.Persistence.Records;
using Template.Application.Records.Queries.GetRecordById;
using Template.Persistence.Configurations.Dapper;
using Template.Persistence.Configurations.EntityFramework;
using Template.Persistence.Constants;

namespace Template.Persistence.Records;

public sealed class RecordQuery(
    EFReadDataContext context,
    DapperConnectionFactory connectionFactory)
    : IRecordQuery
{
    public async Task<RecordDto?> GetByIdAsync(int id)
    {
        using var connection = connectionFactory.CreateReadConnection();

        return await connection.QuerySingleOrDefaultAsync<RecordDto>(
            StoredProcedures.Records.GetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }
}
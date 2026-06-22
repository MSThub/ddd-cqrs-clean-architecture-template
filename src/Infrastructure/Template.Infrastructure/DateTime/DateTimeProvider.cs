using Template.Contracts.DateTime;

namespace Template.Infrastructure.DateTime;

public class DateTimeProvider : IDateTimeProvider
{
    public System.DateTime UtcNow { get; }
}
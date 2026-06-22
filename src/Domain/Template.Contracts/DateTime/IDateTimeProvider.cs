
namespace Template.Contracts.DateTime;

public interface IDateTimeProvider
{
    System.DateTime UtcNow { get; }
}
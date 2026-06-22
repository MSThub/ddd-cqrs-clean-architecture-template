using Template.Contracts.Persistence;

namespace Template.Persistence.Configurations.EntityFramework;

public class EFUnitOfWork(
    EFWriteDataContext dataContext)
    : IUnitOfWork
{
    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}
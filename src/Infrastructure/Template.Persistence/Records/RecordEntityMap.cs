using Template.Domain.Records.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Template.Persistence.Records;

public class RecordEntityMap : IEntityTypeConfiguration<Record>
{
    public void Configure(EntityTypeBuilder<Record> builder)
    {
        builder.ToTable("Records");
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).IsRequired();
        builder.Property(_ => _.Name).IsRequired();
    }
}
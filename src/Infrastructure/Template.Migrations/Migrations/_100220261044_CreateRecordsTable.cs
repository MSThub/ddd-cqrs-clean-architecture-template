using FluentMigrator;

namespace Template.Migrations.Migrations;

[Migration(100220261044)]
public class _100220261044_CreateRecordsTable : Migration
{
    public override void Up()
    {
        Create.Table("Records")
            .WithColumn("Id").AsInt32().Identity().PrimaryKey()
            .WithColumn("Name").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Records");
    }
}
using FluentMigrator;

namespace Template.Migrations.Migrations;

[Migration(140220260912)]
public class _140220260912_CreateGetRecordByIdSP : Migration
{
    public override void Up()
    {
        var sql = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory,
                "Sql/StoredProcedures/GetRecordById.sql"));

        Execute.Sql(sql);
    }

    public override void Down()
    {
        Execute.Sql("DROP PROCEDURE IF EXISTS dbo.GetRecordById");
    }
}
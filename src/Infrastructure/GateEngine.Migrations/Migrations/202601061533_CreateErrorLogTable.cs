using FluentMigrator;

namespace GateEngine.Migrations.Migrations;

[Migration(202601061533)]
public class _202601061533_CreateErrorLogTable : Migration
{
    public override void Up()
    {

        Create.Table("ErrorLogs")
            .WithColumn("ErrorLog_Id").AsString().PrimaryKey().NotNullable()
            .WithColumn("ErrorLog_Message").AsString().Nullable()
            .WithColumn("ErrorLog_StackTrace").AsString().Nullable()
            .WithColumn("ErrorLog_Path").AsString().Nullable()
            .WithColumn("ErrorLog_StatusCode").AsInt32()
            .WithColumn("ErrorLog_CreatedAt").AsDateTime2();
    }

    public override void Down()
    {
        Delete.Table("ErrorLogs");
    }
}

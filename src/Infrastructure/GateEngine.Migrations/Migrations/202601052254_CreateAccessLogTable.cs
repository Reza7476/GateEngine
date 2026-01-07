using FluentMigrator;

namespace GateEngine.Migrations.Migrations;

[Migration(202601052254)]
public class _202601052254_CreateAccessLogTable : Migration
{

    public override void Up()
    {
        Create.Table("AccessLogs")
             .WithColumn("AccessLog_Id").AsString().PrimaryKey().NotNullable()
             .WithColumn("GateId").AsString().NotNullable()
             .WithColumn("UserId").AsString().NotNullable()
             .WithColumn("AccessLog_Method").AsByte()
             .WithColumn("AccessLog_TimeStamp").AsDateTime();

        Create.Index("IX_AccessLogs_AccessTime")
           .OnTable("AccessLogs")
           .OnColumn("AccessLog_TimeStamp");
    }
    public override void Down()
    {
        Delete.Table("AccessLogs");
    }
}

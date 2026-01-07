using FluentMigrator;

namespace GateEngine.Migrations.Migrations;


[Migration(202601052237)]
public class _202601052237_CreateGateTable : Migration
{

    public override void Up()
    {
        Create.Table("Gates")
             .WithColumn("Gate_Id").AsString().NotNullable().PrimaryKey()
             .WithColumn("Gate_Name").AsString().NotNullable()
             .WithColumn("Gate_Location").AsString().NotNullable()
             .WithColumn("Gate_SecretKey").AsString().NotNullable()
             .WithColumn("Gate_IP").AsString().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Gates");
    }
}

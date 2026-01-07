using FluentMigrator;

namespace GateEngine.Migrations.Migrations;

[Migration(202601052035)]
public class _202601052035_CreateRoleTable : Migration
{

    public override void Up()
    {
        Create.Table("Roles")
             .WithColumn("Role_Id").AsString().PrimaryKey()
             .WithColumn("Role_Name").AsString()
             .WithColumn("Role_Description").AsString();
    }

    public override void Down()
    {
        Delete.Table("Roles");
    }
}

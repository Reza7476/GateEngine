using FluentMigrator;

namespace GateEngine.Migrations.Migrations;

[Migration(202601052210)]
public class _202601052210_CreateUserRolesTable : Migration
{

    public override void Up()
    {
        Create.Table("UserRoles")
            .WithColumn("UserId").AsString().NotNullable()
            .WithColumn("RoleId").AsString().NotNullable();
        
        Create.PrimaryKey("PK_UserRoles")
            .OnTable("UserRoles")
            .Columns("UserId", "RoleId");

        Create.ForeignKey("FK_UserRoles_Users")
            .FromTable("UserRoles")
            .ForeignColumn("UserId")
            .ToTable("Users")
            .PrimaryColumn("User_Id")
            .OnDelete(System.Data.Rule.Cascade);
        
        Create.ForeignKey("FK_UserRoles_Roles")
            .FromTable("UserRoles")
            .ForeignColumn("RoleId")
            .ToTable("Roles")
            .PrimaryColumn("Role_Id")
            .OnDelete(System.Data.Rule.None);

    }
    public override void Down()
    {
        Delete.Table("UserRoles");
    }
}

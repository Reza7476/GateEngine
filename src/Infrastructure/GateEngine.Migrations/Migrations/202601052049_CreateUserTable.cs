using FluentMigrator;
using System.Data;

namespace GateEngine.Migrations.Migrations;

[Migration(202601052049)]
public class _202601052049_CreateUserTable : Migration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("User_Id").AsString().PrimaryKey().NotNullable()
            .WithColumn("User_FirstName").AsString().NotNullable()
            .WithColumn("User_LastName").AsString().NotNullable()
            .WithColumn("User_FatherName").AsString()
            .WithColumn("User_NationalId").AsAnsiString(10).NotNullable()
            .WithColumn("User_Mobile").AsAnsiString(14).NotNullable()
            .WithColumn("User_HashPassword").AsString().Nullable()
            .WithColumn("User_SaltPassword").AsString().Nullable()
            .WithColumn("User_Email").AsString().Nullable()
            .WithColumn("User_MIFAREId").AsString().Nullable()
            .WithColumn("User_FaceId").AsString().Nullable()
            .WithColumn("User_QRId").AsString().Nullable()
            .WithColumn("User_MagnetismCardId").AsString().Nullable()
            .WithColumn("User_LoginFailedCount").AsInt16()
            .WithColumn("User_LockUntil").AsDateTime2().Nullable()
            .WithColumn("CategoryId").AsString().NotNullable()
            .WithColumn("User_ValidTo").AsDateTime2()
            .WithColumn("User_UpdatedAt").AsDateTime2();
        Create.ForeignKey("FK_Users_Categories")
            .FromTable("Users")
            .ForeignColumn("CategoryId")
            .ToTable("Categories")
            .PrimaryColumn("Category_Id")
            .OnDelete(Rule.None);

        Create.Index("IX_Users_NationalId")
            .OnTable("Users")
            .OnColumn("User_NationalId")
            .Unique();

    }

    public override void Down()
    {
        Delete.Table("Users");
    }
}

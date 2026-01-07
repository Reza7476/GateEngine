using FluentMigrator;

namespace GateEngine.Migrations.Migrations;

[Migration(202601051833)]
public class _202601051833_CreateCategoryTable : Migration
{

    public override void Up()
    {
        Create.Table("Categories")
            .WithColumn("Category_Id").AsString().PrimaryKey().NotNullable()
            .WithColumn("Category_Name").AsString().NotNullable()
            .WithColumn("Category_Description").AsString().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Categories");
    }
}

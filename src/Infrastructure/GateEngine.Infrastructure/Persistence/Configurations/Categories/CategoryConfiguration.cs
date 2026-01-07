using GateEngine.Domain.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.Categories;
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories").HasKey(_ => _.Category_Id);
     
        builder.Property(_ => _.Category_Id).IsRequired();
        
        builder.Property(_ => _.Category_Name).IsRequired();
        
        builder.Property(_ => _.Category_Description).IsRequired(false);
    }
}

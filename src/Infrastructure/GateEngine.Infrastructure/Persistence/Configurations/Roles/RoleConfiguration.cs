using GateEngine.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.Roles;
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles").HasKey(_ => _.Role_Id);
        
        builder.Property(_ => _.Role_Name).IsRequired();
        
        builder.Property(_ => _.Role_Description).IsRequired(false);
    }
}

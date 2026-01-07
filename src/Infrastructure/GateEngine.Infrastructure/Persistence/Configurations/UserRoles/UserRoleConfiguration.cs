using GateEngine.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.UserRoles;
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");
        
        builder.HasKey(_ => new { _.UserId, _.RoleId });
        
        builder.Property(_ => _.UserId).IsRequired();
        
        builder.Property(_=>_.RoleId).IsRequired();

        builder.HasOne(_ => _.User)
            .WithMany(_ => _.UserRoles)
            .HasForeignKey(_ => _.UserId)
            .OnDelete(DeleteBehavior.Cascade);
             
        builder.HasOne(_ => _.Role)
            .WithMany(_ => _.UserRoles)
            .HasForeignKey(_ => _.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

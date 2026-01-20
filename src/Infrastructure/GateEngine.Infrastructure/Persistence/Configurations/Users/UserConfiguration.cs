using GateEngine.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.Users;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users").HasKey(_ => _.User_Id);

        builder.Property(_ => _.User_Id).IsRequired();

        builder.Property(_ => _.User_FirstName).IsRequired();

        builder.Property(_ => _.User_LastName).IsRequired();

        builder.Property(_ => _.User_FatherName).IsRequired(false);

        builder.Property(_ => _.User_NationalId).IsRequired();

        builder.Property(_ => _.User_Mobile).IsRequired();

        builder.Property(_ => _.User_HashPassword).IsRequired(false);

        builder.Property(_ => _.User_SaltPassword).IsRequired(false);

        builder.Property(_ => _.User_Email).IsRequired(false);

        builder.Property(_ => _.User_MIFAREId).IsRequired(false);

        builder.Property(_ => _.User_FaceId).IsRequired(false);

        builder.Property(_ => _.User_MagnetismCardId).IsRequired(false);

        builder.Property(_ => _.User_QRId).IsRequired(false);

        builder.Property(_ => _.User_LoginFailedCount);

        builder.Property(_ => _.User_LockUntil).IsRequired(false);

        builder.Property(_ => _.CategoryId).IsRequired();

        builder.Property(_ => _.User_ValidTo);

        builder.Property(_ => _.User_UpdatedAt);

        builder.HasIndex(_ => _.User_NationalId)
               .IsUnique()
               .HasDatabaseName("IX_Users_NationalId");

        builder.HasOne(_ => _.Category)
            .WithMany(_ => _.Users)
            .HasForeignKey(_ => _.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

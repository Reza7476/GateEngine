using GateEngine.Domain.Entities.Gates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.Gates;
public class GateConfiguration : IEntityTypeConfiguration<Gate>
{
    public void Configure(EntityTypeBuilder<Gate> builder)
    {
        builder.ToTable("Gates").HasKey(_ => _.Gate_Id);

        builder.Property(_=>_.Gate_Id).IsRequired();
        
        builder.Property(_=>_.Gate_Name).IsRequired();
        
        builder.Property(_=>_.Gate_Location).IsRequired();
        
        builder.Property(_ => _.Gate_SecretKey).IsRequired();
        
        builder.Property(_ => _.Gate_IP).IsRequired(false); 
    }
}

using GateEngine.Domain.Entities.ErrorLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.ErrorLogs;
public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLog>
{
    public void Configure(EntityTypeBuilder<ErrorLog> builder)
    {
        builder.ToTable("ErrorLogs").HasKey(_ => _.ErrorLog_Id);

        builder.Property(_=>_.ErrorLog_Id).IsRequired();
        
        builder.Property(_=>_.ErrorLog_Message).IsRequired(false);
        
        builder.Property(_=>_.ErrorLog_StackTrace).IsRequired(false);
        
        builder.Property(_=>_.ErrorLog_Path).IsRequired(false);
        
        builder.Property(_=>_.ErrorLog_StatusCode).IsRequired();
        
        builder.Property(_=>_.ErrorLog_CreatedAt).IsRequired();

    }
}

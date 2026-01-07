using GateEngine.Domain.Entities.AccessLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GateEngine.Infrastructure.Persistence.Configurations.AccessLogs;
public class AccessLogConfiguration : IEntityTypeConfiguration<AccessLog>
{
    public void Configure(EntityTypeBuilder<AccessLog> builder)
    {
        builder.ToTable("AccessLogs").HasKey(_ => _.AccessLog_Id);

        builder.Property(_ => _.AccessLog_Id).IsRequired();

        builder.Property(_ => _.GateId).IsRequired();

        builder.Property(_ => _.UserId).IsRequired();

        builder.Property(_ => _.AccessLog_Method);

        builder.Property(_ => _.AccessLog_TimeStamp);
    }
}

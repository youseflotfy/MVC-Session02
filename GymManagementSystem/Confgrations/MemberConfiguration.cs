using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Confgrations
{
    public class MemberConfiguration :GymUserConfigration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void  Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("JoinDate");

            base.Configure(builder);

        }
    }
}

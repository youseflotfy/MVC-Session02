using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Confgrations
{
    public class MemberShipConfigration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(ms => ms.Id);
            builder.Property(ms => ms.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(ms => ms.Plan).WithMany(p => p.PlanSubscription).HasForeignKey(ms => ms.PlanId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(ms => ms.Member).WithMany(m => m.MemberSubscription).HasForeignKey(ms => ms.MemberId).OnDelete(DeleteBehavior.Restrict);
            builder.Ignore(ms => ms.Stutes);
        }
    }
}

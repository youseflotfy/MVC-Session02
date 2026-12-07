using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Confgrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Seesion_CapcatyCheck", "Capacity between 1 AND 25");
                T.HasCheckConstraint("Seesion_EndCheck", "EndDate>StartDate");

            });
            builder.HasOne(s => s.Trainer).WithMany(t => t.Sessions).OnDelete(DeleteBehavior.Restrict);
            
            
        }
    }
}

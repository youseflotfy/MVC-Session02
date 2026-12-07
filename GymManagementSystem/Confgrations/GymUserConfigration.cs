using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Confgrations
{
    public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T :GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(g => g.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(g => g.phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(g =>g.Email).IsUnique();
            builder.HasIndex(g => g.phone).IsUnique();

            builder.ComplexProperty(g => g.Address);
            builder.ToTable(T => 
            {
                T.HasCheckConstraint("Email_CheckConstrain", "Email like '_%@_%._%'");
                T.HasCheckConstraint("Phone_CheckConstrain", "Len(Phone)= 11 And (Phone like'010%'or Phone like'011%' or Phone like'012%' or Phone like'015%')");

            });


        }
    }
}

using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceApi.Configurations
{
    public class RolesConfig : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(r => new { r.RoleName, r.UserId });

            builder.Property(r => r.RoleName)
                   .IsRequired()
                        .HasMaxLength(50);

            builder.HasOne(r => r.User)
                   .WithMany()
                       .HasForeignKey(r => r.UserId)
                            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

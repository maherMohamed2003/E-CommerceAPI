using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceApi.Configurations
{
    public class CartConfig : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");
            builder.HasKey(x => x.Id);
            
            builder.HasOne(x => x.User)
                .WithOne(x => x.Cart)
                .HasForeignKey<Cart>(x => x.UserId)
                    .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired();
            
            builder.HasMany(x => x.CartItems)
                .WithOne(x => x.Cart)
                    .HasForeignKey(x => x.CartId)
                        .OnDelete(DeleteBehavior.Cascade);

        }
    }
}

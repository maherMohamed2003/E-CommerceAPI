using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceApi.Configurations
{
    public class CartItemConfig : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("Cart Items");
            builder.HasKey(x => new { x.ProductId, x.CartId });

            builder.HasOne(x => x.Product)
                .WithMany(c => c.CartItems).HasForeignKey(x => x.ProductId);

            builder.HasOne(x => x.Cart)
                .WithMany(c => c.CartItems).HasForeignKey(x => x.CartId);

        }
    }
}

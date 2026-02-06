using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceApi.Configurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            
            builder.HasKey(x => x.Id);
            
            builder.Property(x => x.Name)
                .HasColumnName("Product Name")
                    .HasColumnType("VARCHAR")
                        .HasMaxLength(50)
                            .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Product Deescription")
                    .HasColumnType("VARCHAR")
                        .HasMaxLength(500)
                            .IsRequired();
            
            builder.Property(x => x.DiscountPercentage).HasDefaultValue(0);
            
            builder.Property(x => x.Price).IsRequired();
            
            // One Category Many Products
            builder.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                    .HasForeignKey(x => x.CategoryId)
                        .OnDelete(DeleteBehavior.NoAction)
                            .IsRequired();

            //One Product many Reviews
            builder.HasMany(x => x.Reviews)
                .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                        .OnDelete(DeleteBehavior.NoAction);

            // One User Many Products
            builder.HasOne(x => x.User)
                .WithMany(x => x.Products)
                    .HasForeignKey(x => x.SellerId)
                        .OnDelete(DeleteBehavior.NoAction)
                            .IsRequired();
            //one product many Images
            builder.HasMany(x => x.Images)
                .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                        .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

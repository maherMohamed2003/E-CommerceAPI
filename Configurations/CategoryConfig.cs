using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceApi.Configurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasColumnName("Category Name").HasColumnType("VARCHAR").HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasColumnName("Category Description").HasColumnType("VARCHAR").HasMaxLength(500).IsRequired();
        }
    }
}

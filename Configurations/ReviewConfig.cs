using E_CommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Configurations
{
    public class ReviewConfig : IEntityTypeConfiguration<Review>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Comment)
                .HasColumnName("Review Comment")
                    .HasColumnType("VARCHAR")
                        .IsRequired()
                            .HasMaxLength(500);
            
 
        }
    }
    
}

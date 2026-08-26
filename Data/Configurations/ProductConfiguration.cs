using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mini_Erp_Usnig_asp.net.Models;

namespace Mini_Erp_Using_asp.net.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasIndex(p => p.SKU).IsUnique();
            builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(150);

            
            builder.Property(p => p.CostPrice).HasColumnType("decimal(18,2)");
            builder.Property(p => p.SellingPrice).HasColumnType("decimal(18,2)");

           // Configure the one-to-many relationship explicitly.
            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
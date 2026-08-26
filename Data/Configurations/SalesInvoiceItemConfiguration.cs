using Microsoft.EntityFrameworkCore;
using Mini_Erp_Usnig_asp.net.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mini_Erp_Usnig_asp.net.Data.Configurations
{
    public class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<SalesInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
        {
            builder.Property(i =>  i.SellingPrice).HasColumnType("decimal(18,2)");
            builder.Property(i => i.LineTotal).HasColumnType("decimal(18,2)");

            builder.HasOne(i=>i.SalesInvoice).WithMany(s=>s.InvoiceItems).HasForeignKey(i => i.SalesInvoiceId).
                OnDelete(DeleteBehavior.Cascade);
            builder.HasOne((i => i.Product)).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

            
        }
    }
}

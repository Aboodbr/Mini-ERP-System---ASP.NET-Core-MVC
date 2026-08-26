using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mini_Erp_Usnig_asp.net.Models;

namespace Mini_Erp_Usnig_asp.net.Data.Configurations
{
    public class PurchaseInvoiceConfiguration:IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
            builder.HasOne(i=>i.Supplier).WithMany(s=>s.purchaseInvoices).HasForeignKey(i => i.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

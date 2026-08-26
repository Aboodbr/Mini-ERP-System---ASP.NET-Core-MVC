using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mini_Erp_Usnig_asp.net.Models;

namespace Mini_Erp_Usnig_asp.net.Data.Configurations
{
    public class PurchaseInvoicesItemsConfiguration:IEntityTypeConfiguration<PurchaseInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoiceItem> builder)
        {
            builder.Property(i => i.CostPrice).HasColumnType("decimal(18,2)");
            builder.Property(i => i.LineTotal).HasColumnType("decimal(18,2)");

            builder.HasOne(i => i.PurchaseInvoice).WithMany(s => s.InvoiceItems).HasForeignKey(i => i.PurchaseInvoiceId).
                OnDelete(DeleteBehavior.Cascade);
            builder.HasOne((i => i.Product)).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mini_Erp_Usnig_asp.net.Models;
using Microsoft.Data.SqlClient;

namespace Mini_Erp_Usnig_asp.net.Data.Configurations
{
    public class SalesInvoiceConfiguration:IEntityTypeConfiguration<SaleInvoice>
    {
        public void Configure(EntityTypeBuilder <SaleInvoice> builder)
        {
            builder.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
            builder.HasOne(i => i.Customer).WithMany(c => c.SalesInvoices)
                .HasForeignKey(i => i.CustomerId).OnDelete(DeleteBehavior.Restrict);
                 
        }
    }
}

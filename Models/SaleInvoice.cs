namespace Mini_Erp_Usnig_asp.net.Models
{
  
    public class SaleInvoice:BaseInvoice
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<SalesInvoiceItem> InvoiceItems { get; set; } = new HashSet<SalesInvoiceItem>();

    }
}

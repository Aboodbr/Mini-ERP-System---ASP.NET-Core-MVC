namespace Mini_Erp_Usnig_asp.net.Models
{
    public class SalesReturn:BaseInvoice
    {
        public Customer Customer { get; set; }
        public int CustomerId { get; set; }
        public int? OriginalSalesInvoiceId { get; set; }
        public SaleInvoice OriginalSalesInvoice { get; set; }

        public ICollection<SalesReturnItem> ReturnItems { get; set; } = new HashSet<SalesReturnItem>();
    }
}

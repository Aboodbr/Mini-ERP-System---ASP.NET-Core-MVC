namespace Mini_Erp_Usnig_asp.net.Models
{
    public class PurchaseInvoice:BaseInvoice
    {
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }
        public ICollection<PurchaseInvoiceItem> InvoiceItems { get; set; } =new HashSet<PurchaseInvoiceItem>();

    }
}

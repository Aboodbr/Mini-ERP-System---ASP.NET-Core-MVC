namespace Mini_Erp_Usnig_asp.net.Models
{
    public class PurchaseReturn:BaseInvoice
    {
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }

        public int? OriginalPurchaseInvoiceId { get; set; }
        public PurchaseInvoice OriginalPurchaseInvoice { get; set; }

        public ICollection<PurchaseReturnItem> ReturnItems { get; set; } = new HashSet<PurchaseReturnItem>();
    }
}

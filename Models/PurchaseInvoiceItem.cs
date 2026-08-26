namespace Mini_Erp_Usnig_asp.net.Models
{
    public class PurchaseInvoiceItem:BaseInvoceItem
    {
        public int PurchaseInvoiceId { get; set; }
        public PurchaseInvoice PurchaseInvoice { get; set; }
        public decimal CostPrice { get; set; }
    }
}

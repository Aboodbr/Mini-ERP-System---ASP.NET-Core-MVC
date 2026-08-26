namespace Mini_Erp_Usnig_asp.net.Models
{
    public class SalesInvoiceItem:BaseInvoceItem
    {
        public int SalesInvoiceId { get; set; }
        public SaleInvoice SalesInvoice { get; set; }
        public decimal SellingPrice { get; set; }


    }
}

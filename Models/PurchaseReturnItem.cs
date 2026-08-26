namespace Mini_Erp_Usnig_asp.net.Models
{
    public class PurchaseReturnItem:BaseInvoceItem
    {
        public int PurchaseReturnId { get; set; }
        public PurchaseReturn PurchaseReturn { get; set; }
        public decimal ReturnPrice { get; set; }
    }
}

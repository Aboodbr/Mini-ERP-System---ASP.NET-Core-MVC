namespace Mini_Erp_Usnig_asp.net.Models
{
    public class SalesReturnItem:BaseInvoceItem
    {
        public int SalesReturnId { get; set; }
        public SalesReturn SalesReturn { get; set; }
        public decimal ReturnPrice { get; set; }
    }
}

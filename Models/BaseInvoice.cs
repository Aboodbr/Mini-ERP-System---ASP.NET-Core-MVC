namespace Mini_Erp_Usnig_asp.net.Models
{
    public enum InvoiceStatus
    {
        Draft, Approved, Cancelled
    }
    public abstract class BaseInvoice
    {
        public int Id { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    }
}

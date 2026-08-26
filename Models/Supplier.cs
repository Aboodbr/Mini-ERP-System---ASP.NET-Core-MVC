namespace Mini_Erp_Usnig_asp.net.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal Balance { get; set; }
        public ICollection<PurchaseInvoice> purchaseInvoices { get; set; } = new HashSet<PurchaseInvoice>();

    }
}
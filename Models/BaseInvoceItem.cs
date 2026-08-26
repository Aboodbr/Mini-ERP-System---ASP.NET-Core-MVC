namespace Mini_Erp_Usnig_asp.net.Models
{
    public abstract class BaseInvoceItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}

namespace Mini_Erp_Usnig_asp.net.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }

        public Category Category { get; set; } // To get name of category without join 
        public int CategoryId { get; set; } //FK
    }
}

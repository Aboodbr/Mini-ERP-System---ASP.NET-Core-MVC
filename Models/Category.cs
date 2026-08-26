namespace Mini_Erp_Usnig_asp.net.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();// use hashset bc It prevents duplicate items and provides better performance when searching, adding, and deleting.
    }
}

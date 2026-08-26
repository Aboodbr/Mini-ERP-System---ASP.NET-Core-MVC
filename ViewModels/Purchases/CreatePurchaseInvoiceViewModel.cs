using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mini_Erp_Usnig_asp.net.ViewModels.Purchases
{
    
    public class PurchaseInvoiceItemViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

       
        [Required]
        public decimal CostPrice { get; set; }
    }

   
    public class CreatePurchaseInvoiceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a supplier")]
        public int SupplierId { get; set; } 

        [Required]
        public InvoiceStatus Status { get; set; }

        public List<PurchaseInvoiceItemViewModel> Items { get; set; } = new List<PurchaseInvoiceItemViewModel>();
    }
}
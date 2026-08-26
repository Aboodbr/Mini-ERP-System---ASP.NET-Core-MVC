using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mini_Erp_Usnig_asp.net.ViewModels.PurchaseReturns
{
    public class PurchaseReturnItemViewModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal ReturnCost { get; set; }
    }

    public class CreatePurchaseReturnViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "يرجى اختيار المورد")]
        public int SupplierId { get; set; }
        public InvoiceStatus Status { get; set; }
        public List<PurchaseReturnItemViewModel> Items { get; set; } = new List<PurchaseReturnItemViewModel>();
    }
}
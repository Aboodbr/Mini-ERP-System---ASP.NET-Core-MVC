using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mini_Erp_Usnig_asp.net.ViewModels.SalesReturns
{
    public class SalesReturnItemViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        public decimal ReturnPrice { get; set; }
    }

    public class CreateSalesReturnViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a customer")]
        public int CustomerId { get; set; }

        [Required]
        public InvoiceStatus Status { get; set; }

        public List<SalesReturnItemViewModel> Items { get; set; } = new List<SalesReturnItemViewModel>();
    }
}
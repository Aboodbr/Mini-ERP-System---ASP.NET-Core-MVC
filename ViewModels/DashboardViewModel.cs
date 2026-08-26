using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;

namespace Mini_Erp_Usnig_asp.net.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProductsCount { get; set; }
        public int TotalCustomersCount { get; set; }

        public decimal TotalSalesAmount { get; set; }
        public decimal TotalPurchasesAmount { get; set; }
        public decimal TotalReturnsAmount { get; set; }

        public List<Product> LowStockProducts { get; set; } = new List<Product>();

        public List<SaleInvoice> RecentSales { get; set; } = new List<SaleInvoice>();
    }
}
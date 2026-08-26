using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;

namespace Mini_Erp_Usnig_asp.net.ViewModels
{
    public class DashboardViewModel
    {
        // إحصائيات عامة
        public int TotalProductsCount { get; set; }
        public int TotalCustomersCount { get; set; }

        // إجماليات مالية (للفواتير المعتمدة فقط)
        public decimal TotalSalesAmount { get; set; }
        public decimal TotalPurchasesAmount { get; set; }
        public decimal TotalReturnsAmount { get; set; }

        // تنبيهات النواقص (منتجات قارب رصيدها على الانتهاء)
        public List<Product> LowStockProducts { get; set; } = new List<Product>();

        // آخر عمليات البيع
        public List<SaleInvoice> RecentSales { get; set; } = new List<SaleInvoice>();
    }
}
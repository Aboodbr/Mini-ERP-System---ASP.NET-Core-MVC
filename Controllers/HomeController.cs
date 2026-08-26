using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // 1. جلب البيانات الأساسية
            var products = await _unitOfWork.Products.GetAllAsync();
            var customers = await _unitOfWork.Customers.GetAllAsync();

            // جلب الفواتير المعتمدة فقط لأنها هي التي تؤثر مالياً
            var sales = await _unitOfWork.SaleInvoices.GetAllAsync(i => i.Status == InvoiceStatus.Approved, "Customer");
            var purchases = await _unitOfWork.PurchaseInvoices.GetAllAsync(i => i.Status == InvoiceStatus.Approved);
            var returns = await _unitOfWork.SalesReturns.GetAllAsync(i => i.Status == InvoiceStatus.Approved);

            // 2. تعبئة الـ ViewModel
            var model = new DashboardViewModel
            {
                TotalProductsCount = products.Count(),
                TotalCustomersCount = customers.Count(),

                TotalSalesAmount = sales.Sum(s => s.TotalAmount),
                TotalPurchasesAmount = purchases.Sum(p => p.TotalAmount),
                TotalReturnsAmount = returns.Sum(r => r.TotalAmount),

                // جلب المنتجات التي رصيدها أقل من 10 للتنبيه
                LowStockProducts = products.Where(p => p.StockQuantity < 10).OrderBy(p => p.StockQuantity).ToList(),

                // جلب أحدث 5 فواتير مبيعات
                RecentSales = sales.OrderByDescending(s => s.InvoiceDate).Take(5).ToList()
            };

            return View(model);
        }
    }
}
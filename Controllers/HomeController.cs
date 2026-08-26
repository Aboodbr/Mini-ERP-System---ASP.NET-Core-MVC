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

            var products = await _unitOfWork.Products.GetAllAsync();
            var customers = await _unitOfWork.Customers.GetAllAsync();

            // Calculate totals based only on approved invoices to accurately reflect financial impact.
            var sales = await _unitOfWork.SaleInvoices.GetAllAsync(i => i.Status == InvoiceStatus.Approved, "Customer");
            var purchases = await _unitOfWork.PurchaseInvoices.GetAllAsync(i => i.Status == InvoiceStatus.Approved);
            var returns = await _unitOfWork.SalesReturns.GetAllAsync(i => i.Status == InvoiceStatus.Approved);


            var model = new DashboardViewModel
            {
                TotalProductsCount = products.Count(),
                TotalCustomersCount = customers.Count(),

                TotalSalesAmount = sales.Sum(s => s.TotalAmount),
                TotalPurchasesAmount = purchases.Sum(p => p.TotalAmount),
                TotalReturnsAmount = returns.Sum(r => r.TotalAmount),

                // Retrieve items with critically low stock to trigger dashboard alerts.
                LowStockProducts = products.Where(p => p.StockQuantity < 10).OrderBy(p => p.StockQuantity).ToList(),


                RecentSales = sales.OrderByDescending(s => s.InvoiceDate).Take(5).ToList()
            };

            return View(model);
        }
    }
}
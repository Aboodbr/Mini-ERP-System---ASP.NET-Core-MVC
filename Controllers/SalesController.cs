using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_Erp_Usnig_asp.net.ViewModels.Sales;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Sales")]
    public class SalesController : Controller
    {
        private readonly ISalesService _salesService;
        private readonly IUnitOfWork _unitOfWork;

        public SalesController(ISalesService salesService, IUnitOfWork unitOfWork)
        {
            _salesService = salesService;
            _unitOfWork = unitOfWork;
        }

        // ==================== GET: Index ====================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Eager loading Customer data
            var invoices = await _unitOfWork.SaleInvoices.GetAllAsync(includeProperties: "Customer");
            return View(invoices.OrderByDescending(i => i.InvoiceDate));
        }

        // ==================== GET: Details ====================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0) return NotFound();

            var invoice = await _unitOfWork.SaleInvoices.GetFirstOrDefaultAsync(
                filter: i => i.Id == id,
                includeProperties: "Customer,InvoiceItems,InvoiceItems.Product"
            );

            if (invoice == null) return NotFound();
            return View(invoice);
        }

        // ==================== GET: Create ====================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new CreateSalesInvoiceViewModel());
        }

        // ==================== POST: Create ====================
        [HttpPost]
        public async Task<IActionResult> Create(CreateSalesInvoiceViewModel model)
        {
            if (!ModelState.IsValid || model.Items == null || !model.Items.Any())
            {
                await LoadDropdowns();
                ModelState.AddModelError("", "Please check invoice data and add at least one item.");
                return View(model);
            }

            var invoiceEntity = new SaleInvoice
            {
                CustomerId = model.CustomerId,
                Status = model.Status,
                InvoiceItems = model.Items.Select(i => new SalesInvoiceItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    SellingPrice = i.SellingPrice
                }).ToList()
            };

            var isSuccess = await _salesService.CreateSalesInvoiceAsync(invoiceEntity);

            if (isSuccess)
            {
                TempData["SuccessMessage"] = "Invoice saved successfully!";
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns();
            ModelState.AddModelError("", "Not enough stock available for approval. Save as Draft instead.");
            return View(model);
        }

        // ==================== GET: Edit ====================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _unitOfWork.SaleInvoices.GetFirstOrDefaultAsync(
                i => i.Id == id, "InvoiceItems");

            // Cannot edit if not draft
            if (invoice == null || invoice.Status != InvoiceStatus.Draft) return NotFound();

            var model = new CreateSalesInvoiceViewModel
            {
                Id = invoice.Id,
                CustomerId = invoice.CustomerId,
                Status = invoice.Status,
                Items = invoice.InvoiceItems.Select(i => new SalesInvoiceItemViewModel
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    SellingPrice = i.SellingPrice
                }).ToList()
            };

            await LoadDropdowns();
            return View(model);
        }

        // ==================== POST: Edit ====================
        [HttpPost]
        public async Task<IActionResult> Edit(CreateSalesInvoiceViewModel model)
        {
            if (!ModelState.IsValid) { await LoadDropdowns(); return View(model); }

            var existingInvoice = await _unitOfWork.SaleInvoices.GetFirstOrDefaultAsync(
                i => i.Id == model.Id, "InvoiceItems");

            if (existingInvoice == null || existingInvoice.Status != InvoiceStatus.Draft) return NotFound();

            // 1. Update Header
            existingInvoice.CustomerId = model.CustomerId;
            existingInvoice.Status = model.Status;

            // 2. Remove old items
            foreach (var oldItem in existingInvoice.InvoiceItems.ToList())
            {
                _unitOfWork.SalesInvoicesItem.Delete(oldItem);
            }

            // 3. Add new items
            decimal total = 0;
            foreach (var newItem in model.Items)
            {
                var lineTotal = newItem.Quantity * newItem.SellingPrice;
                total += lineTotal;

                existingInvoice.InvoiceItems.Add(new SalesInvoiceItem
                {
                    ProductId = newItem.ProductId,
                    Quantity = newItem.Quantity,
                    SellingPrice = newItem.SellingPrice,
                    LineTotal = lineTotal
                });

                // Deduct stock if status changed to Approved during Edit
                if (model.Status == InvoiceStatus.Approved)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(newItem.ProductId);
                    if (product.StockQuantity < newItem.Quantity)
                    {
                        await LoadDropdowns();
                        ModelState.AddModelError("", $"Not enough stock for Product ID {newItem.ProductId}");
                        return View(model);
                    }
                    product.StockQuantity -= newItem.Quantity;
                    _unitOfWork.Products.Update(product);
                }
            }

            existingInvoice.TotalAmount = total;
            _unitOfWork.SaleInvoices.Update(existingInvoice);
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = "Invoice updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ==================== POST: Delete ====================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _unitOfWork.SaleInvoices.GetByIdAsync(id);

            if (invoice == null || invoice.Status != InvoiceStatus.Draft)
            {
                TempData["ErrorMessage"] = "Cannot delete an approved invoice!";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.SaleInvoices.Delete(invoice);
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = "Invoice deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Helper Method
        private async Task LoadDropdowns()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();
            ViewBag.Customers = new SelectList(customers, "Id", "Name");
            ViewBag.Products = new SelectList(products, "Id", "Name");
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_Erp_Usnig_asp.net.ViewModels.Purchases;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Purchases")]
    public class PurchasesController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IUnitOfWork _unitOfWork;

        public PurchasesController(IPurchaseService purchaseService, IUnitOfWork unitOfWork)
        {
            _purchaseService = purchaseService;
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {

            var invoices = await _unitOfWork.PurchaseInvoices.GetAllAsync(includeProperties: "Supplier");
            return View(invoices.OrderByDescending(i => i.InvoiceDate));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0) return NotFound();

            var invoice = await _unitOfWork.PurchaseInvoices.GetFirstOrDefaultAsync(
                filter: i => i.Id == id,
                includeProperties: "Supplier,InvoiceItems,InvoiceItems.Product"
            );

            if (invoice == null) return NotFound();
            return View(invoice);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new CreatePurchaseInvoiceViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePurchaseInvoiceViewModel model)
        {
            if (!ModelState.IsValid || model.Items == null || !model.Items.Any())
            {
                await LoadDropdowns();
                ModelState.AddModelError("", "Please check invoice data and add at least one item.");
                return View(model);
            }

            var invoiceEntity = new PurchaseInvoice
            {
                SupplierId = model.SupplierId,
                Status = model.Status,
                InvoiceItems = model.Items.Select(i => new PurchaseInvoiceItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    CostPrice = i.CostPrice
                }).ToList()
            };

            var isSuccess = await _purchaseService.CreatePurchaseInvoiceAsync(invoiceEntity);

            if (isSuccess)
            {
                TempData["SuccessMessage"] = "Purchase Invoice saved successfully!";
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns();
            ModelState.AddModelError("", "Error occurred while saving the invoice.");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetFirstOrDefaultAsync(
                i => i.Id == id, "InvoiceItems");

            // Prevent modification of approved invoices to maintain data integrity.
            if (invoice == null || invoice.Status != InvoiceStatus.Draft) return NotFound();

            var model = new CreatePurchaseInvoiceViewModel
            {
                Id = invoice.Id,
                SupplierId = invoice.SupplierId,
                Status = invoice.Status,
                Items = invoice.InvoiceItems.Select(i => new PurchaseInvoiceItemViewModel
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    CostPrice = i.CostPrice
                }).ToList()
            };

            await LoadDropdowns();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CreatePurchaseInvoiceViewModel model)
        {
            if (!ModelState.IsValid) { await LoadDropdowns(); return View(model); }

            var existingInvoice = await _unitOfWork.PurchaseInvoices.GetFirstOrDefaultAsync(
                i => i.Id == model.Id, "InvoiceItems");

            if (existingInvoice == null || existingInvoice.Status != InvoiceStatus.Draft) return NotFound();


            existingInvoice.SupplierId = model.SupplierId;
            existingInvoice.Status = model.Status;


            foreach (var oldItem in existingInvoice.InvoiceItems.ToList())
            {
                _unitOfWork.PurchaseInvoicesItem.Delete(oldItem);
            }


            decimal total = 0;
            foreach (var newItem in model.Items)
            {
                var lineTotal = newItem.Quantity * newItem.CostPrice;
                total += lineTotal;

                existingInvoice.InvoiceItems.Add(new PurchaseInvoiceItem
                {
                    ProductId = newItem.ProductId,
                    Quantity = newItem.Quantity,
                    CostPrice = newItem.CostPrice,
                    LineTotal = lineTotal
                });
            }
            existingInvoice.TotalAmount = total;

            // Delegate processing to the service layer if the invoice state transitions to approved.
            if (existingInvoice.Status == InvoiceStatus.Approved)
            {
                var success = await _purchaseService.CreatePurchaseInvoiceAsync(existingInvoice);
                if (!success)
                {
                    await LoadDropdowns();
                    ModelState.AddModelError("", "Failed to approve the purchase invoice.");
                    return View(model);
                }
                return RedirectToAction(nameof(Index));
            }


            _unitOfWork.PurchaseInvoices.Update(existingInvoice);
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = "Invoice updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null || invoice.Status != InvoiceStatus.Draft)
            {
                TempData["ErrorMessage"] = "Cannot delete an approved invoice!";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.PurchaseInvoices.Delete(invoice);
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = "Invoice deleted successfully.";
            return RedirectToAction(nameof(Index));
        }


        private async Task LoadDropdowns()
        {
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();

            ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");
            ViewBag.Products = new SelectList(products, "Id", "Name");
        }
    }
}
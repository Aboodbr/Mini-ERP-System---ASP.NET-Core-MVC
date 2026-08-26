using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_Erp_Usnig_asp.net.ViewModels.SalesReturns;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;

namespace Mini_Erp_Usnig_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Sales")]
    public class SalesReturnsController : Controller
    {
        private readonly ISalesReturnService _salesReturnService;
        private readonly IUnitOfWork _unitOfWork;

        public SalesReturnsController(ISalesReturnService salesReturnService, IUnitOfWork unitOfWork)
        {
            _salesReturnService = salesReturnService;
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var retruns = await _unitOfWork.SalesReturns.GetAllAsync();
            return View(retruns.OrderByDescending(r => r.InvoiceDate));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0) { return NotFound(); }
            var salesReturn = await _unitOfWork.SalesReturns.GetFirstOrDefaultAsync(
                r => r.Id == id, "Customer,ReturnItems,ReturnItems.Product"
                );
            if (salesReturn == null) { return NotFound(); ; }
          
            return View(salesReturn);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new CreateSalesReturnViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSalesReturnViewModel model)
        {
            if (!ModelState.IsValid || model.Items == null || !model.Items.Any())
            {
                await LoadDropdowns();
                ModelState.AddModelError("", "Please check data and add at least one item.");
                return View(model);
            }
            var retrunEntity = new SalesReturn
            {
                CustomerId = model.CustomerId,
                Status = model.Status,
                ReturnItems = model.Items.Select(i => new SalesReturnItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    ReturnPrice = i.ReturnPrice,
                }).ToList()
            };
            var isSuccess = await _salesReturnService.CreateSalesRetrunAsync(retrunEntity);
            if (isSuccess)
            {
                TempData["SuccessMessage"] = "Sales Return saved successfully!";
                return RedirectToAction(nameof(Index));
            }
            await LoadDropdowns();
            ModelState.AddModelError("", "Error occurred while saving the return.");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var SalesReturn = await _unitOfWork.SalesReturns.GetFirstOrDefaultAsync(
                r => id == r.Id, "ReturnItems");
            if (SalesReturn == null || SalesReturn.Status != InvoiceStatus.Draft) return NotFound();
            var model = new CreateSalesReturnViewModel
            {
                Id = SalesReturn.Id,
                CustomerId = SalesReturn.CustomerId,
                Status = SalesReturn.Status,
                Items = SalesReturn.ReturnItems.Select(i => new SalesReturnItemViewModel
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    ReturnPrice = i.ReturnPrice,

                }).ToList()
            };
            await LoadDropdowns();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CreateSalesReturnViewModel model)
        {
            if (!ModelState.IsValid) { await LoadDropdowns();return View(model); }
            var existRetrun = await _unitOfWork.SalesReturns.GetFirstOrDefaultAsync(
                r => r.Id==model.Id, "ReturnItems");
            if (existRetrun == null || existRetrun.Status != InvoiceStatus.Draft) return NotFound();
            existRetrun.CustomerId = model.CustomerId;
            existRetrun.Status = model.Status;
            foreach (var oldItem in existRetrun.ReturnItems.ToList())
            {
                _unitOfWork.SalesReturnsItem.Delete(oldItem);
            }
            decimal total = 0;
            foreach (var newItem in model.Items)
            {
                var linetotal = newItem.Quantity * newItem.ReturnPrice;
                total += linetotal;
                existRetrun.ReturnItems.Add(new SalesReturnItem
                {
                    ProductId = newItem.ProductId,
                    Quantity = newItem.Quantity,
                    ReturnPrice = newItem.ReturnPrice,
                    LineTotal = linetotal,
                });
            }
            existRetrun.TotalAmount = total;
            if(existRetrun.Status == InvoiceStatus.Approved)
            {
                var success = await _salesReturnService.CreateSalesRetrunAsync(existRetrun);
                if (!success)
                {
                    await LoadDropdowns();
                    ModelState.AddModelError("", "Failed to approve the return.");
                    return View(model);
                }
                return RedirectToAction(nameof(Index));

            }
            _unitOfWork.SalesReturns.Update(existRetrun);
            await _unitOfWork.CompleteAsync();
            TempData["SuccessMessage"] = "Return updated successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var salesReturn = await _unitOfWork.SalesReturns.GetByIdAsync(id);

            if (salesReturn == null || salesReturn.Status != InvoiceStatus.Draft)
            {
                TempData["ErrorMessage"] = "Cannot delete an approved return!";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.SalesReturns.Delete(salesReturn);
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = "Return deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();

            ViewBag.Customers = new SelectList(customers, "Id", "Name");
            ViewBag.Products = new SelectList(products, "Id", "Name");
        }

    }
}

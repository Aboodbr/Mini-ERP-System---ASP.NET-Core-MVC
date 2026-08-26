using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using Mini_Erp_Usnig_asp.net.ViewModels.PurchaseReturns;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Usnig_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Purchases")]
    public class PurchaseReturnsController : Controller
    {
        private readonly IPurchaseReturnService _returnService;
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseReturnsController(IPurchaseReturnService returnService, IUnitOfWork unitOfWork)
        {
            _returnService = returnService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var returns = await _unitOfWork.PurchaseReturn.GetAllAsync(includeProperties: "Supplier");
            return View(returns.OrderByDescending(r => r.InvoiceDate));
        }

        public async Task<IActionResult> Details(int id)
        {
            var data = await _unitOfWork.PurchaseReturn.GetFirstOrDefaultAsync(r => r.Id == id, "Supplier,ReturnItems,ReturnItems.Product");
            return data == null ? NotFound() : View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new CreatePurchaseReturnViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePurchaseReturnViewModel model)
        {
            if (ModelState.IsValid && model.Items.Any())
            {
                var returnEntity = new PurchaseReturn
                {
                    SupplierId = model.SupplierId,
                    Status = model.Status,
                    ReturnItems = model.Items.Select(i => new PurchaseReturnItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        ReturnPrice = i.ReturnCost
                    }).ToList()
                };

                if (await _returnService.CreatePurchaseReturnAsync(returnEntity))
                    return RedirectToAction(nameof(Index));
            }
            await LoadDropdowns();
            return View(model);
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Suppliers = new SelectList(await _unitOfWork.Suppliers.GetAllAsync(), "Id", "Name");
            ViewBag.Products = new SelectList(await _unitOfWork.Products.GetAllAsync(), "Id", "Name");
        }
    }
}
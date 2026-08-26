using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using System.Threading.Tasks;

namespace Mini_Erp_Usnig_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Storekeeper")]
    public class InventoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _unitOfWork.Products.GetAllAsync(includeProperties: "Category");
            return View(products);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View(new Product());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model)
        {
            // Exclude navigation properties from model validation.
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                await _unitOfWork.Products.AddAsync(model);
                await _unitOfWork.CompleteAsync();

                TempData["SuccessMessage"] = "تم إضافة الصنف الجديد بنجاح!";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return NotFound();

            await LoadCategories();
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model)
        {
            // Exclude navigation properties from model validation.
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _unitOfWork.Products.Update(model);
                await _unitOfWork.CompleteAsync();

                TempData["SuccessMessage"] = "تم تحديث بيانات الصنف بنجاح!";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(model);
        }
private async Task LoadCategories()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
    }
}